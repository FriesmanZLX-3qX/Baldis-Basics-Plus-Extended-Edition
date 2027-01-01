using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Helpers;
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
            InitializeOther();
            EditorInterfaceModes.AddModeCallback(InitializeTools);
        }

        private static void InitializeVisuals()
        {
            #region Activities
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

            #region Objects
            GameObject visual1 = EditorInterface.CloneToPrefabStripMonoBehaviors(ObjectCache.Objects["starOrbPre"],
            [
                typeof(BillboardUpdater),
            typeof(AnimatedSpriteRotator)
            ]);

            BoxCollider box1 = visual1.GetComponent<BoxCollider>();
            if (box1 is null)
            {
                box1 = visual1.AddComponent<BoxCollider>();
                box1.size = new(2f, 2f, 2f);
            }
            visual1.layer = 13;
            box1.gameObject.layer = 13;
            MovableObjectInteraction interaction1 = box1.gameObject.AddComponent<MovableObjectInteraction>();
            interaction1.allowedRotations = RotateAxis.Pitch;
            interaction1.allowedAxis = MoveAxis.All;
            EditorInterface.AddObjectVisual("StarOrb", visual1, true);
            EditorInterface.AddObjectVisual("die_machine", ObjectCache.Objects["die_machine"], true);
            EditorInterface.AddObjectVisualWithCustomBoxCollider("qMarkSpring", ObjectCache.Objects["qMarkSpringPre"], new(2f, 4.5f, 1f), new(0.5f, 1));
            #endregion
        }

        private static void InitializeRooms()
        {
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Floor");
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Wall");
            LevelStudioPlugin.Instance.selectableTextures.Add("ExtendedClass_Ceiling");
            LevelStudioPlugin.Instance.defaultRoomTextures.Add("ExtendedClass", new("ExtendedClass_Floor", "ExtendedClass_Wall", "ExtendedClass_Ceiling"));

            LevelStudioPlugin.Instance.selectableTextures.Add("OldLibraryWall");
            LevelStudioPlugin.Instance.defaultRoomTextures.Add("OldLibrary", new("BlueCarpet", "OldLibraryWall", "None"));
        }

        private static void InitializeOther()
        {
            LevelStudioPlugin.Instance.selectableStickers.Add("ViewerMail");
            LevelStudioPlugin.Instance.stickerSprites.Add("ViewerMail", AssetCache.sprites["viewerMailSticker"]);
        }

        private static void InitializeTools(EditorMode mode, bool vanillaCompliant)
        {
            EditorInterfaceModes.AddToolToCategory(mode, "activities", new ActivityTool("ext_math_machine", AssetCache.sprites["editor_extended_math_machine"], 0.0f));
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("ExtendedClass", AssetCache.sprites["editor_extendedclass"]));
            EditorInterfaceModes.AddToolToCategory(mode, "structures", new ObjectToolNoRotation("StarOrb", AssetCache.sprites["editor_starOrb"], 5f));
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("OldLibrary", AssetCache.sprites["editor_oldlibrary"]), true);
            EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("die_machine", AssetCache.sprites["editor_diemachine"]));
            EditorInterfaceModes.AddToolToCategory(mode, "structures", new ObjectToolNoRotation("qMarkSrping", AssetCache.sprites["editor_qmarkspring"]));
        }
    }
}
