using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Tosox.DynamicItemWeights.Configuration;
using Tosox.DynamicItemWeights.Helpers;
using Tosox.DynamicItemWeights.Patches;

namespace Tosox.DynamicItemWeights
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log { get; private set; }

        public override void Load()
        {
            Log = base.Log;
            Settings.Init(Config);

            if (!TareWeightDB.Load())
            {
                Log.LogWarning("Plugin will be disabled");
                return;
            }

            new ItemWeightPatch().Enable();
            new ItemRefreshPatch().Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
