using System.Collections.Generic;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Cache
{
    internal static class ObjectCache
    {
        public static Dictionary<string, GameObject> Objects = [];
        public static Dictionary<string, IButtonReceiver> Receivers = [];
        public static Dictionary<string, PosterObject> Posters = [];
        public static Dictionary<string, ItemObject> ItemObjects = [];
        public static Dictionary<string, Entity> Entities = [];
        public static Dictionary<string, StructureBuilder> Structures = [];
    }
}
