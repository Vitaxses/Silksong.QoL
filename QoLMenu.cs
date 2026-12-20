using System.Diagnostics.CodeAnalysis;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using Silksong.ModMenu.Elements;
using Silksong.ModMenu.Models;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;

using LS = TeamCherry.Localization.LocalisedString;

namespace QoL;

public static class QoLMenu
{
    public const string I18NId = "org.silksong-modding.i18n";
    public const string Sheet = $"Mods.{Plugin.Id}";

    private static bool UseLangFiles = false;

    public static ScrollingMenuScreen Create(ConfigFile config)
    {
        UseLangFiles = Chainloader.PluginInfos.ContainsKey(I18NId);

        var screen = new ScrollingMenuScreen("QoL");

        var sectionEntries = config.GroupBy(entry => entry.Value.Definition.Section).Where(g => g.Any());
        ConfigEntryFactory factory = new();

        foreach (var section in sectionEntries)
        {
            var title = UseLangFiles ? new LS(Sheet, $"SECTION_{Key(section.Key.Replace(" Modules", ""))}_NAME") : section.Key == "NPC Modules" ? "Boss Modules" : section.Key;
            var builder = new ScrollingMenuScreen(title);

            foreach (var (definition, entry) in section)
                if (GenerateElement(entry, factory, out var element))
                    builder.Add(element);
                else
                    Plugin.Logger.LogError($"Failed to generate menu element for config entry: {entry.Definition.Key}");

            screen.Add(new TextButton(builder));
        }

        return screen;
    }

    public static bool GenerateElement(ConfigEntryBase entry, ConfigEntryFactory factory, [MaybeNullWhen(false)] out MenuElement element)
    {
        element = null;

        if (UseLangFiles)
            element = GenerateLocalizedElement(entry);

        if (element == null && factory.GenerateMenuElement(entry, out var menuElement))
            element = menuElement;

        return element != null;
    }

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.

    private static MenuElement? GenerateLocalizedElement(ConfigEntryBase entry)
    {
        var key = Key(entry.Definition.Key);
        var label = new LS(Sheet, key);
        var desc = new LS(Sheet, $"{key}_DESC");

        switch (entry)
        {
            case ConfigEntry<bool> boolEntry:
            {
                var element = new ChoiceElement<bool>(label, ChoiceModels.ForBool(), desc);
                element.SynchronizeWith(boolEntry);
                return element;
            }

            case { SettingType.IsEnum: true } when ChoiceModels.TryForEnum(entry.SettingType, out ListChoiceModel<object> model):
            {
                var element = new ChoiceElement<object>(label, model, desc);
                element.SynchronizeRawWith(entry);
                return element;
            }
        }

        return null;
    }

#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.


    public static string Key(string key)
    {
        return key.Replace(" ", "_").ToUpper();
    }
    
}