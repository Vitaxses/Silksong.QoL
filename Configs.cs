using BepInEx.Configuration;
using QoL.Patches.Fast;

namespace QoL;

public static class Configs
{
    public static ConfigEntry<bool> FleaTracked { get; private set; } = null!;

    public static ConfigEntry<bool> FasterBellwayTravel { get; private set; } = null!;
    public static ConfigEntry<bool> FasterBellwayBuy { get; private set; } = null!;
    public static ConfigEntry<bool> NoBellBeastSleep { get; private set; } = null!;
    public static ConfigEntry<bool> BellBeastAlwaysReady { get; private set; } = null!;
    public static ConfigEntry<BeastlingCallMode> FasterBeastlingCall { get; private set; } = null!;
    public static ConfigEntry<bool> BellBeastFling { get; private set; } = null!;
    
    public static ConfigEntry<SubmarineSpawnAnim> SubmarineNoFlingAnim { get; private set; } = null!;
    public static ConfigEntry<bool> FasterSubmarineAnimations { get; private set; } = null!;

    public static ConfigEntry<bool> FasterVentricaTravel { get; private set; } = null!;
    public static ConfigEntry<bool> FasterVentricaBuy { get; private set; } = null!;

    public static ConfigEntry<bool> FasterCaretaker { get; private set; } = null!;
    public static ConfigEntry<bool> FasterSeamstress { get; private set; } = null!;
    public static ConfigEntry<bool> FasterShakra { get; private set; } = null!;
    public static ConfigEntry<bool> FasterLaceAct2 { get; private set; } = null!;
    public static ConfigEntry<bool> SkipCaptainOceanRise { get; private set; } = null!;
    public static ConfigEntry<FastCogworkStatues> FasterCogworkStatues { get; private set; } = null!;
    public static ConfigEntry<bool> FasterVaultkeeper { get; private set; } = null!;
    public static ConfigEntry<bool> FasterMelodyObtain { get; private set; } = null!;
    public static ConfigEntry<bool> FasterLoyalMergwin { get; private set; } = null!;

    public static ConfigEntry<bool> FasterBossLoad { get; private set; } = null!;

    public static ConfigEntry<bool> PinPogo { get; private set; } = null!;
    public static ConfigEntry<bool> OldDelversDrillSnareSetter { get; private set; } = null!;

    public static ConfigEntry<bool> OldFloat { get; private set; } = null!;
    public static ConfigEntry<bool> CloaklessClawline { get; private set; } = null!;
    public static ConfigEntry<bool> OldVoltVessels { get; private set; } = null!;
    public static ConfigEntry<bool> BeastBoosts { get; private set; } = null!;
    public static ConfigEntry<bool> BindDashRefresh { get; private set; } = null!;
    public static ConfigEntry<bool> OldScuttlebrace { get; private set; } = null!;
    public static ConfigEntry<bool> OldMist { get; private set; } = null!;
    public static ConfigEntry<bool> TrobbioSkip { get; private set; } = null!;
    public static ConfigEntry<bool> LeverSkips { get; private set; } = null!;
    public static ConfigEntry<bool> PogoStorage { get; private set; } = null!;
    public static ConfigEntry<bool> BenchStorage { get; private set; } = null!;
    public static ConfigEntry<bool> LaceAIManip { get; private set; } = null!;
    public static ConfigEntry<bool> RemoveFaydownNeedolinCheck { get; private set; } = null!;
    public static ConfigEntry<bool> OldPutrifiedPlanks { get; private set; } = null!;

    public static ConfigEntry<bool> SkipCutscene { get; private set; } = null!;
    public static ConfigEntry<bool> SkipAbilityCutscene { get; private set; } = null!;
    public static ConfigEntry<bool> SkipDreamCutscene { get; private set; } = null!;
    public static ConfigEntry<bool> SkipDreamCutsceneFully { get; private set; } = null!;
    public static ConfigEntry<bool> SkipTutorialToolMsg { get; private set; } = null!;
    public static ConfigEntry<bool> SkipWeakness { get; private set; } = null!;

    public static ConfigEntry<bool> InstantLevers { get; private set; } = null!;
    public static ConfigEntry<LiftSpeed> FasterLifts { get; private set; } = null!;
    public static ConfigEntry<TextSpeed> InstantText { get; private set; } = null!;
    public static ConfigEntry<bool> FastUI { get; private set; } = null!;

    public const string TrackerSection = "Tracker Modules";
    public const string BellwaySection = "Bellway Modules";
    public const string SubmarineSection = "Seaswimmer Modules";
    public const string VentricaSection = "Ventrica Modules";
    public const string NPCSection = "NPC Modules";
    public const string NPCIntroSection = "Intro Modules";
    public const string OldPatchSection = "Old Patch Modules";
    public const string ToolPogoSection = "Pogo Modules";
    public const string CutsceneSection = "Cutscene Modules";
    public const string FastSection = "Fast Modules";

    internal static void Bind(ConfigFile config)
    {   
        FleaTracked = config.Bind(TrackerSection, "Count Fleas", false, "Counts saved fleas.");
        // Fishing maybe?
        
        FasterBellwayTravel = config.Bind(BellwaySection, "Faster Bellway Travel Animation", true, "Speeds up arrival and departure animations for Bellway travel.");
        FasterBellwayBuy = config.Bind(BellwaySection, "Faster Bellway Purchase", true, "Speeds up the animation when buying Bellway stations and calls Bell Beast afterwards.");
        NoBellBeastSleep = config.Bind(BellwaySection, "Bell Beast Always Awake", true, "Keeps Bell Beast always awake.");
        BellBeastAlwaysReady = config.Bind(BellwaySection, "Bell Beast Always Ready", false, "Makes Bell Beast always ready at your location.");
        BellBeastFling = config.Bind(BellwaySection, "Bell Beast Fling Control", false, "Control the direction you're flung when your ride ends.");

        FasterBeastlingCall = config.Bind(BellwaySection, "Faster Beastling Call", BeastlingCallMode.Faster, "Speeds up Beastling call performance and travel.");

        SubmarineNoFlingAnim = config.Bind(SubmarineSection, "Hero Spawn Mode", SubmarineSpawnAnim.Outside);
        FasterSubmarineAnimations = config.Bind(SubmarineSection, "Faster Animations", true, "Speeds up arrival and departure animations.");

        FasterVentricaTravel = config.Bind(VentricaSection, "Faster Ventrica Travel Animation", true, "Speeds up arrival and departure animations for Ventrica travel.");
        FasterVentricaBuy = config.Bind(VentricaSection, "Faster Ventrica Purchase", true, "Speeds up the animation when buying Ventrica stations.");

        FasterCaretaker = config.Bind(NPCIntroSection, "Caretaker", true);
        FasterSeamstress = config.Bind(NPCIntroSection, "Seamstress", true);
        FasterShakra = config.Bind(NPCIntroSection, "Shakra", true);
        FasterLaceAct2 = config.Bind(NPCIntroSection, "Lace Act 2 Entrance", true);
        SkipCaptainOceanRise = config.Bind(NPCIntroSection, "Captain Blueblood", true);
        FasterCogworkStatues = config.Bind(NPCIntroSection, "Cogwork Statues Mode", FastCogworkStatues.None);
        FasterVaultkeeper = config.Bind(NPCIntroSection, "Vaultkeeper Cardinius", true);
        FasterLoyalMergwin = config.Bind(NPCIntroSection, "Loyal Mergwin", true);
        FasterMelodyObtain = config.Bind(NPCIntroSection, "Melody Obtain", false);

        FasterBossLoad = config.Bind(NPCSection, "Faster Boss Start", false, "Removes first-time events for bosses.");
        
        PinPogo = config.Bind(ToolPogoSection, "Pinpogos", false);
        OldDelversDrillSnareSetter = config.Bind(ToolPogoSection, "Old Delvers Drill & Snare Setter", false);

        OldFloat = config.Bind(OldPatchSection, "Drifters Cloak Override", false, "Re-adds float override input (Down + Jump).");
        CloaklessClawline = config.Bind(OldPatchSection, "Cloakless Clawline", false);
        BeastBoosts = config.Bind(OldPatchSection, "Beast Boosts", false);
        BindDashRefresh = config.Bind(OldPatchSection, "Bind Dash Refresh", false);
        OldMist = config.Bind(OldPatchSection, "Old Mist", false, "Enables room juggling in the Mist.");
        LeverSkips = config.Bind(OldPatchSection, "Lever Skips", false, "Allows certain levers to be hit through walls.");
        PogoStorage = config.Bind(OldPatchSection, "Pogo Storage", false);
        BenchStorage = config.Bind(OldPatchSection, "Bench Storage", false);
        LaceAIManip = config.Bind(OldPatchSection, "Lace AI Break", false);
        OldScuttlebrace = config.Bind(OldPatchSection, "Old Scuttlebrace", false, "Allows Scuttlebrace wall-jumping off unclingable walls.");
        TrobbioSkip = config.Bind(OldPatchSection, "Trobbio Skip", false, "Allows tools to hit the slide platforms in Whispering Vaults.");
        RemoveFaydownNeedolinCheck = config.Bind(OldPatchSection, "Faydown Cloak Without Needolin", false);
        OldPutrifiedPlanks = config.Bind(OldPatchSection, "Old Putrified Ducts Planks", false);

        SkipCutscene = config.Bind(CutsceneSection, "Skip Cutscenes", true, "Skips cutscenes.");
        SkipAbilityCutscene = config.Bind(CutsceneSection, "Skip Ability Cutscenes", false, "Skips ability pickup cutscenes.");
        SkipDreamCutscene = config.Bind(CutsceneSection, "Skip Dream Cutscenes", true, "Skips dream cutscenes (Needolin & First Sinner).");
        SkipDreamCutsceneFully = config.Bind(CutsceneSection, "Fully Skip Dream Scenes", false, "Skips dream scenes entirely.");
        SkipTutorialToolMsg = config.Bind(CutsceneSection, "Skip Tool Pickup Tutorial", true, "Skips the first tool pickup tutorial.");
        SkipWeakness = config.Bind(CutsceneSection, "Skip Weakness", true, "Removes weakness scenes.");

        InstantLevers = config.Bind(FastSection, "Instant Levers", true, "Removes the delay when hitting a lever.");
        InstantText = config.Bind(FastSection, "Text Speed", TextSpeed.Instant, "Changes text reveal speed.");
        FasterLifts = config.Bind(FastSection, "Lift Speed", LiftSpeed.Fast, "Adjusts lift speed.");
        FastUI = config.Bind(FastSection, "Fast Menu", true, "Removes the menu fade delay.");

        InstantText.SettingChanged += (sender, args) =>
        {
            if (DialogueBox._instance != null)
                DialogueBoxPatch.Postfix_Start(DialogueBox._instance);
                
            if (DialogueYesNoBox._instance != null)
                DialogueYesNoBoxPatch.Postfix_Awake(DialogueYesNoBox._instance);
        };
    }

    public enum FastCogworkStatues
    {
        None,
        LiftUnlocked,
        QuestUnlocked,
        Both
    }

    public enum LiftSpeed
    {
        Vanilla,
        SlightlyFaster,
        Fast,
        VeryFast
    }

    public enum BeastlingCallMode
    {
        Vanilla,
        Faster,
        Skip
    }

    public enum SubmarineSpawnAnim
    {
        Vanilla,
        Outside,
        Inside
    }

    public enum TextSpeed
    {
        Vanilla,
        Faster,
        Instant
    }
}
