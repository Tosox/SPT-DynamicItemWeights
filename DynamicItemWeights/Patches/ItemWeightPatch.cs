using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;
using Tosox.DynamicItemWeights.Configuration;
using Tosox.DynamicItemWeights.Helpers;
using UnityEngine;

namespace Tosox.DynamicItemWeights.Patches
{
    internal class ItemWeightPatch : ModulePatch
    {
        private static readonly HashSet<string> _reportedMissing = new HashSet<string>();

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertyGetter(typeof(Item), nameof(Item.Weight));
        }

        [PatchPostfix]
        public static void PatchPostfix(Item __instance, ref float __result)
        {
            if (!Settings.Enabled.Value)
                return;

            // Only modify items with consumable usage, and leave full ones alone
            if (!UsageHelper.TryGetUsageFraction(__instance, out float usage) || usage >= 0.9999f)
                return;

            float original = __result;
            string templateId = __instance.StringTemplateId;

            // Determine tare weight
            if (!TareWeightDB.TryGet(templateId, out float tareWeight))
            {
                tareWeight = Settings.DefaultTareFraction.Value * original;
                if (_reportedMissing.Add(templateId))
                    Plugin.Log.LogWarning($"Item '{__instance.LocalizedName()}' ({templateId}) not found in tare weight DB, falling back to the default fraction");
            }

            // A fully used item can never weigh more than a full one
            tareWeight = Mathf.Clamp(tareWeight, 0.0f, original);

            __result = Mathf.Lerp(tareWeight, original, usage);
        }
    }
}
