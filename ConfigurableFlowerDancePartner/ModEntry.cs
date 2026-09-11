using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using GenericModConfigMenu;
using HarmonyLib;
using ConfigurableDanceRequirement.Config;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using ConfigurableDanceRequirement.Helpers;
using StardewValley.GameData.Characters;

namespace ConfigurableDanceRequirement
{
    internal sealed class ModEntry : Mod
    {
        internal static IModHelper ModHelper { get; set; } = null!;
        internal static IManifest Manifest { get; set; } = null!;
        internal static IMonitor ModMonitor { get; set; } = null!;
        internal static ModConfig Config { get; set; } = null!;
        internal static Harmony Harmony { get; set; } = null!;

        public override void Entry(IModHelper helper)
        {
            i18n.Init(helper.Translation);
            ModHelper = helper;
            Manifest = ModManifest;
            ModMonitor = Monitor;
            Config = helper.ReadConfig<ModConfig>();
            Harmony = new Harmony(ModManifest.UniqueID);

            Harmony.Patch(
                original: AccessTools.Method(typeof(Event), nameof(Event.answerDialogueQuestion)),
                transpiler: new HarmonyMethod(typeof(ModEntry), nameof(Transpiler))
            );

            Helper.Events.Input.ButtonPressed += OnButtonPressed;
            Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            var codeInstructions = instructions.ToList();
            var matcher = new CodeMatcher(codeInstructions, il);

            try
            {
                matcher.MatchEndForward(
                    new CodeMatch(ins => ins.Calls(AccessTools.Method(typeof(Farmer), nameof(Farmer.getFriendshipLevelForNPC)))),
                    new CodeMatch(OpCodes.Ldc_I4, 1000)
                ).ThrowIfInvalid($"Unable to find entry point for {nameof(Transpiler)}.");

                matcher.SetInstructionAndAdvance(
                    new CodeInstruction(OpCodes.Ldarg_1)
                );

                matcher.Insert(
                    new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(getConfigurableFriendshipRequired)))
                );

                return matcher.InstructionEnumeration();
            }
            catch (Exception e)
            {
                Log.Error($"Failed to apply {nameof(Transpiler)}: {e}");
                return codeInstructions;
            }
        }

        public static int getConfigurableFriendshipRequired(NPC who)
        {
            if (!Config.OverrideCustomRequirement)
            {
                CharacterData? data = who.GetData();
                if (data?.CustomFields is not null &&
                    data.CustomFields.TryGetValue($"{Manifest.UniqueID}", out string? req) &&
                    int.TryParse(req, out int parsedReq))
                {
                    Log.Trace($"{who.Name} has a custom flower dance requirement ({parsedReq}).");
                    return parsedReq;
                }
            }

            int required = Config.PointsRequired;
            // Max for romanceables at 9 hearts and 10 hearts is actually 2249 and 2499 respectively, but letting it go to the round number looks nicer in the config.
            if (required is 2500 or 2250) required--;
            return required;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu != null) Config.SetupConfig(configMenu, ModManifest, Helper);

            if (ModHelper.ModRegistry.IsLoaded("pneuma163.FlowerDancePartnerIdentifier"))
            {
                try
                {
                    Harmony.Patch(
                        original: AccessTools.Method("FlowerDancePartnerIdentifier.ModEntry:WillDance"),
                        transpiler: new HarmonyMethod(typeof(ModEntry), nameof(Transpiler))
                    );
                }
                catch (Exception ex)
                {
                    Log.Error($"Failed to patch Flower Dance Partner Identifier: {ex}");
                }
            }
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;
        }
    }
}