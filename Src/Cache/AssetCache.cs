using BaldisBasicsPlusExtendedEdition.Helpers;
using System.Collections.Generic;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Cache;

internal static class AssetCache
{
    public static Dictionary<string, Sprite> sprites = [];
    public static Dictionary<string, Texture2D> textures = [];
    public static Dictionary<string, AudioClip> clips = [];
    public static Dictionary<string, SoundObject> soundObjs = [];
    public static Dictionary<string, VideoData> videos = [];
    public static Dictionary<string, Material> mats = [];
}