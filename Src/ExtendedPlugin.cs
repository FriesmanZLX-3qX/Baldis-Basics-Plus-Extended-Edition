using BepInEx;
using HarmonyLib;
using MTM101BaldAPI;
using BaldisBasicsPlusExtendedEdition.Managers;
namespace BaldisBasicsPlusExtendedEdition;

[BepInPlugin("zlx.baldiplus.extended.edition", "Baldi's Basics Plus: Extended Edition", "1.0.0.0")]
[BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]
public class ExtendedPlugin : BaseUnityPlugin
{
    public static ExtendedPlugin Instance { get; set; }
    private void Awake()
    {
        Instance = this;
        Harmony harmony = new("zlx.baldiplus.extended.edition");
        harmony.PatchAllConditionals();
        ModCoreManager.StartInitialize();
        MTM101BaldiDevAPI.AddWarningScreen(
            "<color=blue>Baldi's Basics Plus: Extended Edition Beta</color>\n" +
            "This is the beta pre-release version of the mod. " +
            "You are allowed to playtest this mod freely.\n" +
            "However, expect bugs to appear. When they do, please report it to me.", false);
        MTM101BaldiDevAPI.AddWarningScreen(
            "<color=blue>Baldi's Basics Plus: Extended Edition Beta</color>\n" +
            "Also, you can suggest me ideas for the mod. " +
            "I would update on GameBanana if you ask me about it. " +
            "Anyway, enjoy the game!\n\n" +
            "<color=red>YOU HAVE BEEN WARNED</color>", false);
    }
}
