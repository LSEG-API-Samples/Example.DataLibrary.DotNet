using LSEG.Data.Core;
using LSEG.Data.Metadata.Cache;

// **********************************************************************************************************************
// 3.4.03-Metadata-CacheManagement
// The following example demonstrates how to manage the contents of the Metadata Cache.  Applications that preload
// instrument metadata for a large universe of instruments may want to control how much data is retrieved and held in
// memory.  When loading, users can optionally restrict the instrument metadata types requested (e.g. only
// TradingSessions, TimeZone and MarketRulesData), reducing both the volume of data retrieved and the size of the cache.
//
// Once cached, the metadata details for any instrument can be interrogated directly, e.g. to display the TimeZone of an
// instrument.  Individual instruments can be removed from the cache, or the entire cache cleared, when the metadata is
// no longer required.
//
// Note: The metadata service is only available via the Desktop sessions.
// **********************************************************************************************************************
try
{
    // Capability only available using a Desktop session - choose either Workspace HERE (default) or Workspace Classic
    using ISession session = Configuration.Sessions.GetSession(PromptForDesktopSession());

    if (session.Open() == Session.State.Opened)
    {

		// Cache instrument metadata for a specific RIC, limited to only TradingSessions, TimeZone, and MarketRulesData.
		var metadata = MetadataCache.InstrumentMetadata.Definition().Universe("NVDA.O")
                                                                    .InstrumentMetadataTypes(InstrumentMetadataTypes.TradingSessions,
                                                                                             InstrumentMetadataTypes.TimeZone,
                                                                                             InstrumentMetadataTypes.MarketRulesData)
                                                                    .Load();

		// Interrogate the cached instrument metadata for a specific RIC and display the TimeZone field.
		PrintTimeZone("NVDA.O");

		// Cache instrument metadata for a specific RIC, limited to only TradingSessions and TimeZone.
		metadata = MetadataCache.InstrumentMetadata.Definition().Universe("VOD.L")
																.InstrumentMetadataTypes(InstrumentMetadataTypes.TradingSessions,
																						 InstrumentMetadataTypes.TimeZone)
																.Load();

		// Interrogate the cached instrument metadata for a specific RIC and display the TimeZone field.
		PrintTimeZone("VOD.L");

		// Remove the cached instrument metadata for a specific RIC and display the cache contents.
		MetadataCache.InstrumentMetadata.Remove("NVDA.O");
        PrintInstrumentCache("After removing NVDA.O");

		// Clear the entire instrument metadata cache and display the cache contents.
		MetadataCache.InstrumentMetadata.Clear();
        PrintInstrumentCache("After clearing the cache");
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

static void PrintTimeZone(string ric)
{
	var result = MetadataCache.InstrumentMetadata.GetCacheSnapshot(ric);

    // Timezone
    Console.WriteLine($"Timezone for item {result.Item} ==> {result.Data["TimeZone"]}");
}

static void PrintInstrumentCache(string message)
{
	Console.WriteLine($"\nInstrument Cache: {message}");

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