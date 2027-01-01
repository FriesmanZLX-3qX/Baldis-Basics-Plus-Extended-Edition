using System.Collections.Generic;
using UnityEngine;
using BaldisBasicsPlusExtendedEdition.Helpers;
using MTM101BaldAPI;
namespace BaldisBasicsPlusExtendedEdition.Cache;

internal static class ObjectCache
{
    public static Structure_EnvironmentObjectPlacer weightedBuilder;
    public static Dictionary<string, GameObject> Objects = [];
    public static Dictionary<string, IButtonReceiver> Receivers = [];
    public static Dictionary<string, PosterObject> Posters = [];
    public static Dictionary<string, ItemObject> ItemObjects = [];
    public static Dictionary<string, Entity> Entities = [];
    public static Dictionary<string, StructureBuilder> Structures = [];
    public static Dictionary<string, ExtendedStickerData> StickerDatas = [];
    public static Dictionary<string, Sticker> Stickers = [];
}
