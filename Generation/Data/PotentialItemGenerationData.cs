using MTM101BaldAPI;
using MTM101BaldAPI.Registers;
using Newtonsoft.Json;
namespace BaldisBasicsPlusExtendedEdition.Generation.Data
{
    public class PotentialItemGenerationData
    {
        [JsonProperty]
        public string prefab;
        public int weight;
        public string[] bannedFloors;
        public bool enabled;
        public ItemObject Instance
        {
            get
            {
                return ItemMetaStorage.Instance.FindByEnumFromMod(EnumExtensions.GetFromExtendedName<Items>(prefab), ExtendedPlugin.Instance.Info)?.itemObjects[0];
            }
        }
    }
}
