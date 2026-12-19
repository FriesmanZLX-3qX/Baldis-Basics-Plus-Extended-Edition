using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Helpers;
using MTM101BaldAPI.AssetTools;
using PlusLevelStudio;
using PlusLevelStudio.Editor;
using PlusLevelStudio.Editor.Tools;
using System.IO;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Compatibility
{
    internal static class LevelStudioCompatibility
    {
        internal static void Initialize()
        {
            AssetHelper.LocalizeFromFolder(Path.Combine("Compats/LevelStudio/Language/English"), Language.English);
            InitializeVisuals();
            InitializeRooms();
            EditorInterfaceModes.AddModeCallback(InitializeTools);
        }

        private static void InitializeVisuals()
        {
            #region Extended Math Machine
            GameObject visual = EditorInterface.CloneToPrefabStripMonoBehaviors(ObjectCache.Objects["extended_math_machine"]);
            BoxCollider box = visual.transform.Find("Model").GetComponent<BoxCollider>();
            visual.layer = 13;
            box.gameObject.layer = 13;
            Object.DestroyImmediate(visual.transform.Find("Buffer").gameObject);
            MovableObjectInteraction interaction = box.gameObject.AddComponent<MovableObjectInteraction>();
            interaction.allowedRotations = RotateAxis.Yaw;
            interaction.allowedAxis = MoveAxis.All;
            EditorRendererContainer rendererContainer = box.gameObject.AddComponent<EditorRendererContainer>();
            rendererContainer.AddRendererRange(visual.GetComponentsInChildren<Renderer>(), "none");
            EditorDeletableObject deletable = box.gameObject.AddComponent<EditorDeletableObject>();
            deletable.renderContainer = rendererContainer;
            LevelStudioPlugin.Instance.activityDisplays.Add("ext_math_machine", visual);
            #endregion
        }

        private static void InitializeRooms()
        {
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Floor");
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Wall");
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Ceiling");
            LevelStudioPlugin.Instance.defaultRoomTextures.Add("ExtendedClass", new("ExtendedClass_Floor", "ExtendedClass_Wall", "ExtendedClass_Ceiling"));
        }

        private static void InitializeTools(EditorMode mode, bool vanillaCompliant)
        {
            EditorInterfaceModes.AddToolToCategory(mode, "activities", new ActivityTool("ext_math_machine", AssetCache.sprites["editor_extended_math_machine"], 0.0f));
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("ExtendedClass", AssetCache.sprites["editor_extendedclass"]));
        }
    }
}
