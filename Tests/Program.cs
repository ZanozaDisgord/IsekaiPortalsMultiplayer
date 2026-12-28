using IsekaiDungeonsMultiplayer;

static class Program
{
    static int failed;
    static int passed;

    static int Main()
    {
        var live = new HashSet<int> { 15, 17, 19, 22, 53, 54, 55, 58, 59, 62, 63, 64, 68, 73, 74 };
        Check("closed floor partition is dropped", !RanchRules.Keep(72, live));
        Check("live home map partition stays", RanchRules.Keep(15, live));
        Check("open tower floor 73 stays", RanchRules.Keep(73, live));
        Check("open tower floor 74 stays", RanchRules.Keep(74, live));
        Check("capacity is the ColonyTogether list limit", RanchRules.PartitionCapacity == 1024);

        int keptMaps = 0;
        int droppedMaps = 0;
        for (int map = 1; map <= 73; map++)
        {
            if (RanchRules.Keep(map, live)) keptMaps++;
            else droppedMaps++;
        }
        Check("save 47 drops closed map ids", droppedMaps > 0);
        Check("save 47 keeps only live maps through 73", keptMaps == live.Count(id => id <= 73));
        Check("pruned live maps stay under the partition cap", keptMaps * 21 < RanchRules.PartitionCapacity);

        CheckSource();

        Console.WriteLine(failed == 0
            ? $"PASS {passed}"
            : $"FAIL {failed} / {passed + failed}");
        return failed == 0 ? 0 : 1;
    }

    static void CheckSource()
    {
        var root = ModRoot();
        var startup = File.ReadAllText(Path.Combine(root, "Source", "Startup.cs"));
        var prune = File.ReadAllText(Path.Combine(root, "Source", "RanchPrune.cs"));
        var session = File.ReadAllText(Path.Combine(root, "Source", "Session.cs"));
        var expeditions = File.ReadAllText(Path.Combine(root, "Source", "Expeditions.cs"));

        Check("startup installs ranch prune", startup.Contains("RanchPrune.Install(harmony)"));
        Check("ranch manager is pruned before save", prune.Contains("\"RanchManager\"") && prune.Contains("\"SaveRanchManager\""));
        Check("load prunes closed ranch partitions", session.Contains("RanchPrune.Prune()"));
        Check("home colony ranch save is not disabled", !prune.Contains("IsPocketFloor") && !prune.Contains("autoSlaughterManager"));
        Check("parallel tower entry stays", expeditions.Contains("get_LiveFloor") && expeditions.Contains("nameof(Menu)"));
        Check("dungeon cache stays off", !startup.Contains("DungeonCache.Install"));
        Check("empty floors unload through the snapshot", startup.Contains("DungeonUnload.Install(harmony)"));
    }

    static string ModRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Source", "Startup.cs")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("IsekaiPortalsMultiplayer root");
    }

    static void Check(string name, bool ok)
    {
        if (ok)
        {
            passed++;
            Console.WriteLine("ok  " + name);
            return;
        }
        failed++;
        Console.WriteLine("bad " + name);
    }
}
