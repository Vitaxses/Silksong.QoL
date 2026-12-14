using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace QoL.Patches.Cutscene;

[HarmonyPatch(typeof(ToolItem), nameof(ToolItem.Unlock))]
public static class SkipTutorialTool
{
    [HarmonyWrapSafe, HarmonyTranspiler]
    static List<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        int anyIndex = codes.FindIndex(c => c.opcode == OpCodes.Ldfld && c.operand is FieldInfo f && f.Name == nameof(PlayerData.SeenToolGetPrompt));
        int weaponIndex = codes.FindIndex(c => c.opcode == OpCodes.Ldfld && c.operand is FieldInfo f && f.Name == nameof(PlayerData.SeenToolWeaponGetPrompt));

        if (anyIndex < 0 || weaponIndex < 1)
            return codes;

        var newCodes = new List<CodeInstruction>
        {
            new(OpCodes.Ldarg_0),
            new(OpCodes.Call, AccessTools.Method(typeof(SkipTutorialTool), nameof(ShouldShowPrompt))),
            new(OpCodes.Brfalse, codes[weaponIndex + 1].operand),
        };
        
        int start = anyIndex - 1;

        codes.RemoveRange(start, weaponIndex + 1 - start + 1);
        codes.InsertRange(start, newCodes);

        return codes;
    }
    
    static bool ShouldShowPrompt(ToolItem item)
    {
        var pd = PlayerData.instance;
        bool isRed = item.Type == ToolItemType.Red;

        bool orig = !pd.SeenToolGetPrompt || (isRed && !pd.SeenToolWeaponGetPrompt);

        pd.SeenToolGetPrompt = true;
        if (isRed)
            pd.SeenToolWeaponGetPrompt = true;

        return orig && !Configs.SkipTutorialToolMsg.Value;
    }

}