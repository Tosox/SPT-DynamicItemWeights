using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Tosox.DynamicItemWeights.Helpers
{
    internal static class TareWeightDB
    {
        private static readonly string ConfigPath = Path.Combine(
            Path.GetDirectoryName(typeof(TareWeightDB).Assembly.Location), "tareweights.jsonc");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        private static Dictionary<string, float> _tareWeights = [];

        internal static bool Load()
        {
            if (!File.Exists(ConfigPath))
            {
                Plugin.Log.LogError($"Failed to load tare weights: '{ConfigPath}' is missing");
                return false;
            }

            try
            {
                var weights = JsonSerializer.Deserialize<Dictionary<string, float>>(File.ReadAllText(ConfigPath), JsonOptions);
                if (weights == null)
                {
                    Plugin.Log.LogError("Failed to load tare weights: deserialized data is null");
                    return false;
                }

                _tareWeights = weights;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load tare weights: {ex}");
                return false;
            }

            Plugin.Log.LogInfo($"Loaded {_tareWeights.Count} tare weights");
            return true;
        }

        internal static bool TryGet(string templateId, out float tareWeight)
        {
            return _tareWeights.TryGetValue(templateId, out tareWeight);
        }
    }
}
