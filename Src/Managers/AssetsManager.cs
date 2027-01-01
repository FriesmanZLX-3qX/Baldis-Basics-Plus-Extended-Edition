
using BaldisBasicsPlusExtendedEdition.Helpers;
using UnityEngine;
using BaldisBasicsPlusExtendedEdition.Cache;
namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class AssetsManager
{
    private static readonly string textures = "Assets/Textures/";
    private static readonly string studio = "Compats/LevelStudio/UI/";
    private static readonly string items = "Assets/Textures/Items/";
    private static readonly string effectPath = "Assets/Audio/Effects/";
    private static readonly string mp4s = "Assets/Videos/";
    public static void Initialize()
    {
        #region Textures and Sprites
        AssetHelper.AddTexture("emm_front_wrong", textures, "Activities", "EMM_Front_Wrong.png");
        AssetHelper.AddTexture("emm_front_right", textures, "Activities", "EMM_Front_Right.png");
        AssetHelper.AddTexture("emm_front_default", textures, "Activities", "EMM_Front.png");
        AssetHelper.AddTexture("emm_side", textures, "Activities", "EMM_Side.png");
        AssetHelper.AddTexture("emm_back", textures, "Activities", "EMM_Back.png");
        AssetHelper.AddSprite("editor_extended_math_machine", new(0.5f, 0.5f), 50f, studio, "activity_emm.png");
        AssetHelper.AddTexture("ext_extendedclass_ceiling", textures, "Rooms/Ceilings/PurpleCeiling.png");
        AssetHelper.AddTexture("ext_extendedclass_floor", textures, "Rooms/Floors/PurpleFloor.png");
        AssetHelper.AddTexture("ext_extendedclass_wall", textures, "Rooms/Walls/PurpleSaloonWall.png");
        AssetHelper.AddTexture("ext_door_closed", textures, "Rooms/Doors/ExtendedClass_Closed.png");
        AssetHelper.AddTexture("ext_door_open", textures, "Rooms/Doors/ExtendedClass_Open.png");
        AssetHelper.AddTexture("ext_class_bg", textures, "Rooms/MapMat/extendedClass_bg.png");
        AssetHelper.AddSprite("editor_extendedclass", new(0.5f, 0.5f), 50f, studio, "room_extendedclass.png");
        AssetHelper.AddSprite("emm_wallsign_right", new(1f, 0.5f), 35f, textures, "Activities/EMM_WallSign_Right.png");
        AssetHelper.AddSprite("emm_wallsign_left", new(0f, 0.5f), 35f, textures, "Activities/EMM_WallSign_Left.png");
        AssetHelper.AddSprite("die_large", new(0.5f, 0.5f), 50f, items, "Die_Large.png");
        AssetHelper.AddSprite("die_small", new(0.5f, 0.5f), 25f, items, "Die_Small.png");
        AssetHelper.AddSprite("die_object", new(0.5f, 0f), 40f, items, "Die_Large.png");
        AssetHelper.AddTexture("poster_hnt_extendedmathmachine", textures, "Posters/hnt_extendedmathmachine.png");
        AssetHelper.AddSprite("starOrb", new(0.5f, 0.5f), 45f, textures, "StarOrb.png");
        AssetHelper.AddSprite("editor_starOrb", new(0.5f, 0.5f), 50f, studio, "structure_starOrb.png");
        AssetHelper.AddTexture("oldLibraryWall", textures, "Rooms/Walls/LibraryWall.png");
        AssetHelper.AddSprite("editor_oldlibrary", new(0.5f, 0.5f), 50f, studio, "room_oldlib.png");
        AssetHelper.AddSprite("viewerMailSticker", new(0.5f, 0.5f), 45f, textures, "Stickers/Sticker_ViewerMail.png");
        AssetHelper.AddTexture("poster_txt_warning", textures, "Posters/txt_warning.png");
        AssetHelper.AddTexture("machine_die", textures, "Machine_Die.png");
        AssetHelper.AddTexture("machine_die_out", textures, "Machine_Die_Out.png");
        AssetHelper.AddSprite("titleScreen", new(0.5f, 0.5f), 50, textures, "Screen.png");
        AssetHelper.AddTexture("anonymous_button", textures, "Button_Anonymous.png");
        AssetHelper.AddSprite("qmark_spring", new(0.5f, 0f), 60, textures, "Qmark_Spring.png");
        AssetHelper.AddSprite("editor_diemachine", new(0.5f, 0.5f), 50, studio, "object_diemachine.png");
        AssetHelper.AddSprite("editor_qmarkspring", new(0.5f, 0.5f), 50, studio, "structure_qmarkspring.png");
        #endregion

        #region Videos
        AssetHelper.AddVideo("viewer_mail", mp4s, "ViewerMail.mp4");
        #endregion

        #region Sounds
        AssetHelper.AddSoundObjectDirect((effectPath + "Ext_Heavenly.wav"), "ext_heavenly_loopable", "Sfx_Heavenly", SoundType.Effect, color: UnityEngine.Color.white);
        AssetHelper.AddClip("ext_anonymousbutton_press", effectPath, "Ext_AnonymousButton_Press.wav");
        AssetHelper.SoundObjectFromClip(AssetCache.clips["ext_anonymousbutton_press"], "ext_anonymousbutton_press", "Ext_AnonymousButton_Press", SoundType.Effect, Color.white, 0);
        #endregion

        AssetHelper.Localize();
    }
}
