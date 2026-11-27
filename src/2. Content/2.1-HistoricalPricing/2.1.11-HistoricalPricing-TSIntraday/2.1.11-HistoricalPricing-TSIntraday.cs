using Configuration;
using LSEG.Data.Content.HistoricalPricing;
using LSEG.Data.Core;
using Common_Examples;

// **********************************************************************************************************************
// 2.1.11-HistoricalPricing-TSIntraday
// The HistoricalPricing TimeSeries (TS) Intraday example demonstrates minute bars and supports the ability to capture
// realtime INSERTs (new minute bars) and UPDATEs to the latest bar in realtime.
//
// The example uses a common method to display the table of updates and inserts.
//
// Note: Streaming timeseries bars are presently supported for Desktop sessions only.
// **********************************************************************************************************************
try
{
    Common.Prompt = false;

	// Create a Desktop session - choose either Workspace HERE (default) or Workspace Classic
	using ISession session = Sessions.GetSession(PromptForDesktopSession());

    // Open the session
    session.Open();

    // Create a Historical Pricing stream - specifying the desired 'intraday' interval
    var stream = Summaries.Definition("/F.N").Fields("BID", "ASK", "HIGH_1", "LOW_1", "TRDPRC_1", "ACVOL_UNS", "NUM_MOVES")
                                             .Interval(Summaries.Interval.PT1M)
                                             .Sessions(HistoricalPricing.Sessions.normal)
                                             .Count(5)
                                             .GetStream();

    // Specify the TSI lambda expressions to capture 'Insert' and 'Update' events
    stream.OnInsert((data, stream) => Common.DisplayTable($"INSERT: {DateTime.Now}", data.Table))
          .OnUpdate((data, stream) => Common.DisplayTable($"UPDATE: {DateTime.Now}", data.Table))
          .OnStatus((status, stream) => Console.WriteLine($"Status: {status}"))
          .OnError((error, stream) => Console.WriteLine($"Error: {error}"))
          .Open();

    Console.ReadLine();
}
catch (Exception e)
{
    Console.WriteLine($"\n**************\nFailed to execute.");
    Console.WriteLine($"Exception: {e.GetType().Name} {e.Message}");
    if (e.InnerException is not null) Console.WriteLine(e.InnerException);
    Console.WriteLine("***************");
}

static Sessions.SessionTypeEnum PromptForDesktopSession()
{
    Console.WriteLine("Select the Desktop session type:");
    Console.WriteLine("  1. LSEG Workspace HERE (default)");
    Console.WriteLine("  2. LSEG Workspace Classic");
    Console.Write("Choice [1]: ");

    return Console.ReadLine()?.Trim() == "2" ? Sessions.SessionTypeEnum.DESKTOP
                                             : Sessions.SessionTypeEnum.DESKTOPDIRECT;
}

