using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace Tosox.DynamicItemWeights.Helpers
{
    internal static class TareWeightDB
    {
        private const string FileName = "tareweights.jsonc";

        private const string CustomFileTemplate = """
            // Add your own tare weights here, they replace the default ones of the mod.
            // The tare weight is what an item still weighs in kilograms once it is fully used up.
            //
            // Item IDs and default weights:
            // https://github.com/Tosox/SPT-DynamicItemWeights/blob/master/DynamicItemWeights/Resources/tareweights.jsonc
            {
                // "5d1b36a186f7742523398433": 2.500, // Metal fuel tank
            }
            """;

        private static readonly Assembly PluginAssembly = typeof(TareWeightDB).Assembly;
        private static readonly string CustomFilePath = Path.Combine(Path.GetDirectoryName(PluginAssembly.Location), FileName);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        private static Dictionary<string, float> _tareWeights = [];

        internal static void Load()
        {
            _tareWeights = LoadDefaults();
            Dictionary<string, float> customWeights = LoadCustom();

            foreach (var (templateId, tareWeight) in customWeights)
                _tareWeights[templateId] = tareWeight;

            Plugin.Log.LogInfo($"Loaded {_tareWeights.Count} tare weights ({customWeights.Count} custom)");
        }

        internal static bool TryGet(string templateId, out float tareWeight)
        {
            return _tareWeights.TryGetValue(templateId, out tareWeight);
        }

        private static Dictionary<string, float> LoadDefaults()
        {
            using Stream stream = PluginAssembly.GetManifestResourceStream(FileName);
            return JsonSerializer.Deserialize<Dictionary<string, float>>(stream, JsonOptions);
        }

        private static Dictionary<string, float> LoadCustom()
        {
            try
            {
                if (File.Exists(CustomFilePath))
                    return JsonSerializer.Deserialize<Dictionary<string, float>>(File.ReadAllText(CustomFilePath), JsonOptions) ?? [];

                File.WriteAllText(CustomFilePath, CustomFileTemplate);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load custom tare weights from '{CustomFilePath}', using the default ones: {ex.Message}");
            }

            return [];
        }
    }
}
