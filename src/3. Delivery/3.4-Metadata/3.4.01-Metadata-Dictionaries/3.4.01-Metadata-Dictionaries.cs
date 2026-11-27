using LSEG.Data.Core;
using LSEG.Data.Metadata.Cache;
using LSEG.Data.Metadata.Interfaces;

// **********************************************************************************************************************
// 3.4.01-Metadata-Dictionaries
// The following example demonstrates how to use the Metadata Cache to preload static (singleton) metadata, i.e. the FID
// dictionary, Enum dictionary, consolidated fields and global metadata.  When a request requires metadata that is not
// yet cached, the library automatically retrieves it on demand, adding latency to that request.  Because this reference
// data rarely changes, applications typically preload the cache at startup so later requests can be served immediately
// from the cache.
//
// The example first loads all singleton types in a single call, then clears the cache and loads each type
// individually, displaying what has been cached after each request.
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
        // 1. Load ALL singleton metadata types (FID dictionary, Enum dictionary,
        //    consolidated fields (CF_<fields>), global metadata) in one call.
        // ---------------------------------------------------------------------------
        PrintResult("MetadataCache.Load()", MetadataCache.Load());

        MetadataCache.Clear();
		Console.ReadLine();

		// ---------------------------------------------------------------------------
		// 2. Load individual singleton types on demand to observe what is cached per
        //    request.
		// ---------------------------------------------------------------------------
		PrintResult("GlobalMetadata.Load(GlobalMetadata)", MetadataCache.GlobalMetadata.Load());
		PrintResult("FidDictionary.Load(FidDictionary)", MetadataCache.FidDictionary.Load());
		PrintResult("EnumDictionary.Load(EnumDictionary)", MetadataCache.EnumDictionary.Load());
        MetadataCache.Clear();

		// ---------------------------------------------------------------------------
		// 3. Asynchronous load: LoadAsync() returns immediately, freeing the calling
		//    thread to perform other work while the metadata is retrieved.  Here we
		//    simply display progress until the load completes.
		// ---------------------------------------------------------------------------
		var loadTask = MetadataCache.LoadAsync();

		Console.Write("\nMetadataCache.LoadAsync() in progress - performing other work");
		while (!loadTask.IsCompleted)
		{
			Console.Write(".");
			await Task.Delay(300);
		}
		Console.WriteLine();

		PrintResult("MetadataCache.LoadAsync()", await loadTask);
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

static void PrintResult(string label, IMetadataCacheLoaderResponse response)
{
	Console.WriteLine($"\n{label} -> Success={response.IsSuccess}");

    PrintCachedItem("FidDictionary", MetadataCache.FidDictionary);
    PrintCachedItem("EnumDictionary", MetadataCache.EnumDictionary);
    PrintCachedItem("ConsolidatedFields", MetadataCache.ConsolidatedFields);
    PrintCachedItem("GlobalMetadata", MetadataCache.GlobalMetadata);

	foreach (var error in response.Errors)
		Console.WriteLine($"   FAILED {error.MetadataType} '{error.Item}': {error.Error}");
}

static void PrintCachedItem(string label, ISingletonMetadataCache singleton)
{
    var data = singleton.GetCacheSnapshot();
	Console.WriteLine(data.Data is null
		? $"\t{label}: <not cached>"
		: $"\t{label}: cached ({data.Data.Count} top-level fields)");
}
