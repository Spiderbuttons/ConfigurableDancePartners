using System;
using GenericModConfigMenu;
using StardewModdingAPI;

namespace ConfigurableFlowerDancePartner.Config;

public sealed class ModConfig
{
    public int PointsRequired { get; set; } = 0;

    public ModConfig()
    {
        Init();
    }

    private void Init()
    {
        PointsRequired = 0;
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
            name: () => "Friendship Required",
            tooltip: () => "How many hearts you need with an NPC before they'll accept your dance request.",
            getValue: () => PointsRequired,
            setValue: value => PointsRequired = value,
            interval: 25,
            min: 0,
            max: 3750,
            formatValue: i => $"{Math.Round(i / 250f, 1)} <");
    }
}