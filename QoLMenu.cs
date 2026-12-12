using BepInEx.Configuration;
using Silksong.ModMenu.Elements;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;

namespace QoL;

public static class QoLMenu
{   
    public static ScrollingMenuScreen Create(ConfigFile config)
    {
        var screen = new ScrollingMenuScreen("QoL");

        var sectionEntries = config.GroupBy(entry => entry.Value.Definition.Section).Where(g => g.Any());
        ConfigEntryFactory factory = new();

        foreach (var section in sectionEntries)
        {
            var screenBuilder = new ScrollingMenuScreen(section.Key == "NPC Modules" ? "Boss Modules" : section.Key);

            foreach (var (definition, entry) in section)
                if (factory.GenerateMenuElement(entry, out var element))
                    screenBuilder.Add(element);

            screen.Add(new TextButton(screenBuilder));
        }

        return screen;
    }
}