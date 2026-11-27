using System.Diagnostics;
using Microsoft.Identity.Client;

namespace Configuration
{
	// Example MSAL-based authentication provider used to obtain a Microsoft Entra ID access token for the LSEG Data Library for .NET.
	//
	// This class demonstrates how to authenticate a user against their organization's Microsoft Entra tenant, acquire an access token,
	// and supply a valid token to the LSEG Data Library when connecting to LSEG services.
	//
	// The sample uses common MSAL settings such as an authority, redirect URI, requested scopes, and an interactive browser authentication workflow.
	// These values are provided as a reasonable starting point and may need to be adjusted to align with your organization's Entra tenant
	// configuration, application registration, security requirements, and authentication policies.
	//
	// If authentication is unsuccessful, verify you have obtained a valid Client ID and have supplied that value within the Credentials.cs file. In
	// addition, verify that the authority, redirect URI, and requested scopes are configured correctly within your Microsoft Entra environment.
	//
	// The primary purpose of this sample is to demonstrate the process of acquiring a Microsoft Entra access token for use by the LSEG Data Library.
	// It is not intended to prescribe a specific authentication, account selection, or token caching strategy. Organizations may choose to extend
	// this implementation to support persistent token caches, custom account selection logic, additional authentication flows, or other
	// tenant-specific requirements.
	public class MsalClient
	{
		private const string AuthorityUri = "https://login.microsoftonline.com/organizations";
		private const string RedirectUri = "http://localhost";

		private readonly List<string> LoginScopes = ["openid", "profile", "email"];

		private readonly List<string> SilentScopes = [];

		private IPublicClientApplication _pca;

		// Retrieves a Microsoft Entra ID access token for the specified client ID.
		public async Task<string> GetIDPToken(string clientId)
		{
			var scope = $"{clientId}/.default";

			// add the scope
			LoginScopes.Add(scope);
			SilentScopes.Add(scope);

			_pca ??= PublicClientApplicationBuilder
				.Create(clientId)
				.WithAuthority(AuthorityUri)
				.WithRedirectUri(RedirectUri)
				.Build();

			try
			{
				var response = await AcquireTokenAsync();
				return response?.AccessToken;
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine($"Error acquiring token: {ex}");
				Environment.Exit(1);
				return null;
			}
		}

		private async Task<AuthenticationResult> AcquireTokenAsync()
		{
			// Retrieve accounts known to the MSAL token cache.
			//
			// This sample does not configure a persistent token cache, therefore the default MSAL in-memory cache is used. As a result,
			// GetAccountsAsync() will typically return 0 when the application starts because cached accounts are not preserved across
			// application restarts.
			//
			// The logic below is structured to support future cache persistence. If a persistent cache is later configured, previously
			// authenticated accounts may be returned and silent authentication can be attempted without requiring browser interaction.
			var accounts = (await _pca.GetAccountsAsync()).ToList();

			if (accounts.Count == 1)
			{
				try
				{
					// Attempt silent authentication for the cached account. With the default in-memory cache, this path is generally only
					// useful while the current process remains running. With a persistent cache, this can be used across application
					// restarts to avoid prompting the user to sign in again.
					return await _pca
						.AcquireTokenSilent(SilentScopes, accounts[0])
						.ExecuteAsync();
				}
				catch (MsalUiRequiredException)
				{
					return await AcquireTokenInteractiveAsync();
				}
			}

			if (accounts.Count > 1)
			{
				// Multiple accounts can occur when a persistent cache is used and more than one Microsoft Entra identity has been authenticated
				// into the same cache. The application must decide which account to use.
				foreach (var account in accounts)
				{
					Console.WriteLine(account.Username);
				}

				throw new InvalidOperationException(
					"Multiple accounts found. Please select an account to use.");
			}

			return await AcquireTokenInteractiveAsync();
		}

		private async Task<AuthenticationResult> AcquireTokenInteractiveAsync()
		{
			try
			{
				var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));

				return await _pca
					.AcquireTokenInteractive(LoginScopes)
					.WithPrompt(Prompt.NoPrompt)
					.WithSystemWebViewOptions(new SystemWebViewOptions
					{
						OpenBrowserAsync = OpenBrowserAsync
					})
					.ExecuteAsync(cts.Token);
			}
			catch (OperationCanceledException)
			{
				Console.WriteLine("Authentication timed out or canceled.");
			}

			return null;
		}

		private Task OpenBrowserAsync(Uri url)
		{
			Console.WriteLine($"Opening browser to: {url}");

			Process.Start(new ProcessStartInfo
			{
				FileName = "msedge",
				Arguments = $"\"{url}\"",
				UseShellExecute = true
			});

			return Task.CompletedTask;
		}
	}
}
