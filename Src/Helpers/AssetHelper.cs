using UnityEngine;
using MTM101BaldAPI.AssetTools;
using BaldisBasicsPlusExtendedEdition.Cache;
using BepInEx;
using MTM101BaldAPI;
using System.Linq;
using System.IO;
namespace BaldisBasicsPlusExtendedEdition.Helpers;
public static class AssetHelper //the class to help me use my brains
{
    private static readonly BaseUnityPlugin plug = ExtendedPlugin.Instance;
    public static Sprite AddSprite(string key, Vector2 origin, float ppu, params string[] path)
    {
        Sprite sprite = AssetLoader.SpriteFromMod(plug, origin, ppu, path);
        AssetCache.sprites.Add(key, sprite);
        return sprite;
    }

    public static Texture2D AddTexture(string key, params string[] path)
    {
        Texture2D tex = AssetLoader.TextureFromMod(plug, path);
        AssetCache.textures.Add(key, tex);
        return tex;
    }

    public static AudioClip AddClip(string key, params string[] path)
    {
        AudioClip clip = AssetLoader.AudioClipFromMod(plug, path);
        AssetCache.clips.Add(key, clip);
        return clip;
    }

    public static SoundObject SoundObjectFromClip(AudioClip clip, string key, string subtitle, SoundType type, UnityEngine.Color color, float sublength = -1)
    {
        SoundObject sound = ObjectCreators.CreateSoundObject(clip, subtitle, type, color, sublength);
        AssetCache.soundObjs.Add(key, sound);
        return sound;
    }

    public static SoundObject AddSoundObjectDirect(string path, string key, string subtitle, SoundType type, Color color, float sublength = -1)
    {
        SoundObject sound = ObjectCreators.CreateSoundObject(AssetLoader.AudioClipFromMod(plug, path), subtitle, type, color, sublength);
        AssetCache.soundObjs.Add(key, sound);
        return sound;
    }

    public static T LoadAsset<T>(string name) where T : UnityEngine.Object
    {
        return (from x in Resources.FindObjectsOfTypeAll<T>() where x.name == name select x).FirstOrDefault();
    }

    public static void Localize()
    {
        AssetLoader.LocalizationFromMod(ExtendedPlugin.Instance);
    }

    public static void LocalizeFromFolder(string path, Language lan)
    {
        AssetLoader.LoadLocalizationFolder(Path.Combine(AssetLoader.GetModPath(ExtendedPlugin.Instance), path), lan);
    }

    public static VideoData AddVideo(string key, params string[] path)
    {
        string full = Path.Combine(AssetLoader.GetModPath(ExtendedPlugin.Instance), Path.Combine(path));
        VideoData video = new(full);
        AssetCache.videos.Add(key, video);
        return video;
    }
}
