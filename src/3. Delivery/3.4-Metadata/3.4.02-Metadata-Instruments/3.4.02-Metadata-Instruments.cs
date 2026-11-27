using LSEG.Data.Core;
using LSEG.Data.Metadata.Cache;
using LSEG.Data.Metadata.Interfaces;

// **********************************************************************************************************************
// 3.4.02-Metadata-Instruments
// The following example demonstrates how to use the Metadata Cache to preload instrument metadata for a specified
// universe of instruments.  Instrument metadata defines the rules (e.g. trading sessions, time zone and market rules)
// the library uses to build historical bars for the streaming HistoricalPricing interface.  When a streaming request
// requires instrument metadata that is not yet cached, the library automatically retrieves it on demand, adding latency
// to that request.  Applications can preload the metadata for their known instruments, typically at startup, so
// streaming requests can be served immediately from the cache.
//
// The example first loads metadata for a single instrument, then adds more instruments to the existing cache,
// displaying the contents of the cache after each request.
//
// Note: The metadata service is only avalable via the Desktop sessions.
// **********************************************************************************************************************
try
{
    // Capability only available using a Desktop session - choose either Workspace HERE (default) or Workspace Classic
    using ISession session = Configuration.Sessions.GetSession(PromptForDesktopSession());

    if (session.Open() == Session.State.Opened)
    {
		// ---------------------------------------------------------------------------
		// 1. Load instrument metadata for a specified RIC.
		// ---------------------------------------------------------------------------
		var metadata = MetadataCache.InstrumentMetadata.Definition().Universe("GOOGL.O")
																    .Load();
		PrintResult(metadata);

		// ---------------------------------------------------------------------------
		// 2. Add a few more on top of what is already cached...
		// ---------------------------------------------------------------------------
		metadata = MetadataCache.InstrumentMetadata.Definition().Universe("MSFT.O", "AAPL.O")
																.Load();
		PrintResult(metadata);
	}
}
catch (Exception e)
{
    Console.WriteLine($"\n**************\nFailed to execute.");
    Console.WriteLine($"Exception: {e.GetType().Name} {e.Message}");
    if (e.InnerException is not null) Console.WriteLine(e.InnerException);
    Console.WriteLine("***************");
}

static Configuration.Sessions.SessionTypeEnum PromptForDesktopSession()
{
    Console.WriteLine("Select the Desktop session type:");
    Console.WriteLine("  1. LSEG Workspace HERE (default)");
    Console.WriteLine("  2. LSEG Workspace Classic");
    Console.Write("Choice [1]: ");

    return Console.ReadLine()?.Trim() == "2" ? Configuration.Sessions.SessionTypeEnum.DESKTOP
                                             : Configuration.Sessions.SessionTypeEnum.DESKTOPDIRECT;
}

static void PrintResult(IMetadataCacheLoaderResponse response)
{
	Console.WriteLine($"\nInstrument Load -> Success={response.IsSuccess}");

	PrintInstrumentCache();

	foreach (var error in response.Errors)
		Console.WriteLine($"   FAILED {error.MetadataType} '{error.Item}': {error.Error}");
}

static void PrintInstrumentCache()
{
	Console.WriteLine("Instrument Cache:");

	// Retrieve the universe of instruments currently cached in the InstrumentMetadata cache.
	var universe = MetadataCache.InstrumentMetadata.GetCacheUniverse();

	// Iterate through the universe of data within the cache...	
	foreach (var item in universe)
	{
		var data = MetadataCache.InstrumentMetadata.GetCacheSnapshot(item);
		Console.WriteLine(data.Data is null
			? $"\tInstrumentMetadata for {item}: <not cached>"
			: $"\tInstrumentMetadata for {item}: cached ({data.Data.Count} top-level fields)");
	}
}