using System;
using GenericModConfigMenu;
using StardewModdingAPI;

namespace ConfigurableDanceRequirement.Config;

public sealed class ModConfig
{
    public int PointsRequired { get; set; } = 0;
    public bool OverrideCustomRequirement { get; set; } = false;

    public ModConfig()
    {
        Init();
    }

    private void Init()
    {
        PointsRequired = 0;
        OverrideCustomRequirement = false;
    }

    public void SetupConfig(IGenericModConfigMenuApi configMenu, IManifest ModManifest, IModHelper Helper)
    {
        configMenu.Register(
            mod: ModManifest,
            reset: Init,
            save: () => Helper.WriteConfig(this)
        );

        configMenu.AddNumberOption(
            mod: ModManifest,
            name: i18n.Config_FriendshipRequired_Title,
            tooltip: i18n.Config_FriendshipRequired_Description,
            getValue: () => PointsRequired,
            setValue: value => PointsRequired = value,
            interval: 25,
            min: 0,
            max: 2500,
            formatValue: i => $"{Math.Round(i / 250f, 1)} <");

        configMenu.AddBoolOption(
            mod: ModManifest,
            name: i18n.Config_OverrideCustomRequirement_Title,
            tooltip: i18n.Config_OverrideCustomRequirement_Description,
            getValue: () => OverrideCustomRequirement,
            setValue: value => OverrideCustomRequirement = value
        );
    }
}