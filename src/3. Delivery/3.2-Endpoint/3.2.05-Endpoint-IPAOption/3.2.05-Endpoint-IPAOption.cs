using Newtonsoft.Json.Linq;
using LSEG.Data.Core;
using LSEG.Data.Delivery.Request;

namespace _3._2._05_Endpoint_IPAOption
{
    // **********************************************************************************************************************
    // 3.2.05-Endpoint-IPAOption
    // The following example demonstrates the Instrument Pricing Analytics (IPA) API demonstrating Option Pricing.
    //
    // Note: To configure settings for your environment, visit the following files within the .Solutions folder:
    //      1. Configuration.Session to specify the access channel into the platform. Default: Desktop
    //      2. Configuration.Credentials to define your login credentials for the specified access channel.
    // **********************************************************************************************************************
    class Program
    {
        static void Main(string[] _)
        {
            const string intradayEndpoint = "https://api.refinitiv.com/data/quantitative-analytics/v1/financial-contracts";

            try
            {
                // Create the platform session.
                using ISession session = Configuration.Sessions.GetSession();

                // Open the session
                session.Open();

                // IPA - Financial Contracts (Fixed-rate bond - US 10-Year Treasury Bond)
                var response = EndpointRequest.Definition(intradayEndpoint).Method(EndpointRequest.Method.POST)
                                                                           .BodyParameters(new JObject()
                                                                           {
                                                                               ["fields"] = new JArray("InstrumentCode",
                                                                                                       "BondType",
                                                                                                       "IssueDate",
                                                                                                       "EndDate",
                                                                                                       "CouponRatePercent",
                                                                                                       "Accrued",
                                                                                                       "CleanPrice",
                                                                                                       "DirtyPrice",
                                                                                                       "YieldPercent",
                                                                                                       "RedemptionDate",
                                                                                                       "ModifiedDuration",
                                                                                                       "Duration",
                                                                                                       "DV01Bp",
                                                                                                       "AverageLife",
                                                                                                       "Convexity"),
																			   ["universe"] = new JArray(new JObject()
                                                                               {
                                                                                   ["instrumentType"] = "Bond",
                                                                                   ["instrumentDefinition"] = new JObject()
                                                                                   {
                                                                                       ["InstrumentTag"] = "TreasuryBond_10Y",
																					   ["instrumentCode"] = "US10YT=RR"
																				   }
                                                                               })
                                                                           }).GetData();
                if (response.IsSuccess)
                {
                    Console.WriteLine(response.Data.Raw["data"]);
                }
                else
                {
                    Console.WriteLine($"Request failed: {response.HttpStatus}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"\n**************\nFailed to execute.");
                Console.WriteLine($"Exception: {e.GetType().Name} {e.Message}");
                if (e.InnerException is not null) Console.WriteLine(e.InnerException);
                Console.WriteLine("***************");
            }
        }
    }
}
