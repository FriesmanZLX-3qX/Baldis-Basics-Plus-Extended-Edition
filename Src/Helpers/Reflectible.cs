using HarmonyLib;
namespace BaldisBasicsPlusExtendedEdition.Helpers;

public static class Reflectible
{
    public static void SetValue<T>(object instance, string fieldName, T value)
    {
        Traverse.Create(instance).Field(fieldName).SetValue(value);
    }
}
