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

            #region Star Orb
            GameObject visual1 = EditorInterface.CloneToPrefabStripMonoBehaviors(ObjectCache.Objects["starOrbPre"], new System.Type[2]
            {
                typeof(BillboardUpdater),
            typeof(AnimatedSpriteRotator)
            });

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
            LevelStudioPlugin.Instance.selectableStickers.Add("viewer_mail");
            LevelStudioPlugin.Instance.stickerSprites.Add("viewer_mail", AssetCache.sprites["viewerMailSticker"]);
        }

        private static void InitializeTools(EditorMode mode, bool vanillaCompliant)
        {
            EditorInterfaceModes.AddToolToCategory(mode, "activities", new ActivityTool("ext_math_machine", AssetCache.sprites["editor_extended_math_machine"], 0.0f));
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("ExtendedClass", AssetCache.sprites["editor_extendedclass"]));
            EditorInterfaceModes.AddToolToCategory(mode, "structures", new ObjectToolNoRotation("StarOrb", AssetCache.sprites["editor_starOrb"], 5f));
            EditorInterfaceModes.AddToolToCategory(mode, "rooms", new RoomTool("OldLibrary", AssetCache.sprites["editor_oldlibrary"]), true);
        }
    }
}
