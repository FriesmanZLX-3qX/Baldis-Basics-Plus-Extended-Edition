using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using MTM101BaldAPI.AssetTools;
namespace BaldisBasicsPlusExtendedEdition.Generation.Data
{
    public static class DataLoader
    {
        internal static List<T> LoadDirectory<T>(string subdirectory)
        {
            List<T> data = [];
            string directory = Path.Combine(AssetLoader.GetModPath(ExtendedPlugin.Instance), "Data/Generation", subdirectory);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                return data;
            }

            foreach (string file in Directory.GetFiles(directory, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    T entry = JsonConvert.DeserializeObject<T>(json);
                    if (entry != null) data.Add(entry);
                    else
                    {
                        Debug.LogWarning($"Deserializing {file} failed: entry is null");
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log($"Caught an error during deserialization: {ex}");
                }
            }

            return data;
        }
    }
}
