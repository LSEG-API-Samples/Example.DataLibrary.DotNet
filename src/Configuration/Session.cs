using LSEG.Data.Authentication.IdentityProviders;
using LSEG.Data.Core;

namespace Configuration
{
    public static class Sessions
    {
        // ***********************************************************************************************
        // Determine the type of connection below based on your access.
        //
        // Note: Users can utilize their own configuration by setting the connection type as: CONFIG.
        //       This setting allows users to define their own application configuration within their
        //       environment.  Refer to section 4. Extras for more details.
        // ***********************************************************************************************
        public enum SessionTypeEnum
        {
            DESKTOP,       // DesktopSession: LSEG Workspace - desktop application
			DESKTOPDIRECT, // DesktopDirectSession: LSEG Workspace HERE utilizing Microsoft Entra authentication
			RDPv1,         // PlatformSession: Refinitiv Data Platform using v1 authentication
            RDPv2,         // PlatformSession: Refinitiv Data Platform using v2 authentication
            DEPLOYED,      // PlatformSession: Deployed ADS streaming services only
            CONFIG         // Session: Configuration-based session
        };

        // Change the type of Session to switch the access channel
        public static SessionTypeEnum SessionType { get; set; } = SessionTypeEnum.DESKTOP;



		// ** CHANGES BELOW ARE NOT REQUIRED UNLESS YOUR ACCESS REQUIRES ADDITIONAL PARAMETERS **

		// MSAL client used by DesktopDirect sessions to get the Microsoft Entra token
		private static readonly MsalClient _msalClient = new();

		// GetSession
		// Based on the above Session Type, retrieve the Session used to define how you want to access the platform.
		//
		public static ISession GetSession(SessionTypeEnum? session = default, string sessionName = default)
        {
            session ??= SessionType;
            return session switch
            {
                SessionTypeEnum.RDPv1 => PlatformSession.Definition().AppKey(Credentials.AppKey)
                                                                     .OAuthGrantType(new GrantPassword().UserName(Credentials.RDPUser)
                                                                                                        .Password(Credentials.RDPPassword))
                                                                     .TakeSignonControl(true)
                                                                     .GetSession().OnState((state, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
                                                                                  .OnEvent((eventCode, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}")),
                SessionTypeEnum.RDPv2 => PlatformSession.Definition().OAuthGrantType(new ClientCredentials().ClientID(Credentials.RDPClientID)
                                                                                                            .ClientSecret(Credentials.RDPClientSecret))
                                                                     .GetSession().OnState((state, msg, s) =>
                                                                                        Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
                                                                                  .OnEvent((eventCode, msg, s) =>
                                                                                        Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}")),
                SessionTypeEnum.DESKTOP => DesktopSession.Definition().GetSession().OnState((state, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
                                                                      .OnEvent((eventCode, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}")),
				SessionTypeEnum.DESKTOPDIRECT => DesktopDirectSession.Definition()
																 .WithAuthenticationProvider(new EntraAuthenticationProvider(() => _msalClient.GetIDPToken(Credentials.EntraClientID)))
																 .GetSession().OnState((state, msg, s) =>
																					Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
																			  .OnEvent((eventCode, msg, s) =>
																					Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}")),

				SessionTypeEnum.DEPLOYED => PlatformSession.Definition().Host(Credentials.ADSHost)
                                                                        .DacsUserName(Credentials.ADSDacsUser)
                                                                        .DacsPosition(Credentials.ADSDacsPosition)
                                                                        .DacsApplicationID(Credentials.ADSDacsApplicationID)
                                                                        .GetSession().OnState((state, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
                                                                        .OnEvent((eventCode, msg, s) => 
                                                                                        Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}")),
                _ => Session.Definition(sessionName).GetSession().OnState((state, msg, s) =>
                                                                    Console.WriteLine($"{DateTime.Now}: State: {state}. {msg}"))
                                                                 .OnEvent((eventCode, msg, s) =>
                                                                    Console.WriteLine($"{DateTime.Now}: Event: {eventCode}. {msg}"))
            };
        }
    }
}
