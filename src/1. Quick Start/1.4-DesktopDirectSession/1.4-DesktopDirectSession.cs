using LSEG.Data;
using LSEG.Data.Authentication.IdentityProviders;
using LSEG.Data.Core;
using Configuration;

namespace _1._4_DesktopDirectSession
{
	// IMPORTANT:
	//
	// Before running this example, configure a valid Microsoft Entra Client ID in:
	//
	//   ==> Solution/Configuration/Credentials.cs (EntraClientID).
	//
	// If authentication fails after providing a Client ID, your organization may require additional changes
	// to the MSAL configuration in MsalClient.cs to align with your Entra tenant and application registration.	
	internal class Program
	{
		static void Main(string[] _)
		{
			// Programmatically override the default log level defined for the LSEG Data Library.
			Log.Level = NLog.LogLevel.Trace;
			Log.Output = (loginfo, parms) =>
			{
				if (loginfo.FormattedMessage == "Set default HMDS streaming endpoint")
					Console.WriteLine($"Application: {loginfo.Level} - {loginfo.FormattedMessage}");
			};

			try
			{
				// Create a session into the desktop direct environment...
				var session = DesktopDirectSession.Definition().WithAuthenticationProvider(GetAuthenticationProvider())
															   .GetSession().OnState((state, msg, s) => Console.WriteLine($"State: {state}. {msg}"))
																			.OnEvent((eventCode, msg, s) => Console.WriteLine($"Event: {eventCode}. {msg}"));

				if (session.Open() == Session.State.Opened)
					Console.WriteLine("Session successfully opened");
				else
					Console.WriteLine("Session failed to open");
			}
			catch (Exception e)
			{
				Console.WriteLine($"\n**************\nFailed to execute.");
				Console.WriteLine($"Exception: {e.GetType().Name} {e.Message}");
				if (e.InnerException is not null) Console.WriteLine(e.InnerException);
				Console.WriteLine(
					"Unable to acquire a Microsoft Entra token. Verify the Client ID and review the MSAL configuration in MsalClient.cs, as your organization's Entra tenant or application registration may require different settings.");
				Console.WriteLine("***************");
			}
		}

		// Authentication Provider
		// As part of the Desktop Direct session creation, an authentication provider is required to retrieve the Microsoft Entra token 
		// from the customer side.  The authentication provider is implemented using the EntraProvider class, which retrieves the 
		// Microsoft Entra token from the MsalClient class and is provided here as a lambda function.  The EntraProvider class is part 
		// of the LSEG.Data.Authentication.IdentityProviders namespace and is used to provide the Microsoft Entra token to the 
		// LSEG Data Library for authentication.
		private static EntraAuthenticationProvider GetAuthenticationProvider()
		{
			// Example MSAL client to manage and retrieve the Entra token on the customer side
			var msalClient = new MsalClient();

			return new EntraAuthenticationProvider(() =>
			{
				// Retrieve the latest Microsoft Entra token from the clients tenant.
				return msalClient.GetIDPToken(Credentials.EntraClientID);
			});
		}
	}
}
