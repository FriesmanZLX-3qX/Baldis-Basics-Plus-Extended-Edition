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
    }
}
