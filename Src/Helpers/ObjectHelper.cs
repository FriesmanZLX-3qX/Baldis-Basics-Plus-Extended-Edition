using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Game;
using HarmonyLib;
using MonoMod.Utils;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using PlusStudioLevelFormat;
using PlusStudioLevelLoader;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
namespace BaldisBasicsPlusExtendedEdition.Helpers;

public static class ObjectHelper
{
    public static Color extendedClassCol = Color.HSVToRGB(0.8084f, 0.6649f, 0.7490f);
    public static GameObject CreatePrefab(string name, bool setActive)
    {
        GameObject gameObject = new(name);
        gameObject.ConvertToPrefab(setActive: setActive);
        return gameObject;
    }

    public static T CreatePrefab<T>(string name, string key, int variant = 1) where T : MonoBehaviour, IPrefab
    {
        GameObject me = new(name);
        me.ConvertToPrefab(true);
        T pre = me.AddComponent<T>();
        pre.InitializePrefab(variant);
        ObjectCache.Objects.Add(key, me);
        return pre;
    }

    public static GameObject SetSprite(this GameObject obj, Sprite sprite)
    {
        obj.GetOrAddComponent<SpriteRenderer>().sprite = sprite;
        obj.layer = LayerMask.NameToLayer("Billboard");
        obj.GetComponent<SpriteRenderer>().material = ObjectCreators.SpriteMaterial;
        return obj;
    }

    public static RoomFunctionContainer CreateClassFunctionContainer(string name, string posterName, string activityTitle, string activityDesc, int titleHeight = 174, int descHeight = 78)
    {
        RoomFunctionContainer container = Object.Instantiate<RoomFunctionContainer>(AssetHelper.LoadAsset<RoomFunctionContainer>("ClassRoomFunction_MathMachine"));
        container.gameObject.ConvertToPrefab(true);
        container.name = name;
        ChalkboardBuilderFunction function = container.GetComponents<ChalkboardBuilderFunction>()[1];
        PosterObject poster = Object.Instantiate<PosterObject>(function.GetChalkboard());
        poster.name = posterName;
        poster.textData[0].textKey = activityTitle;
        poster.textData[1].textKey = activityDesc;
        IntVector2 position1 = poster.textData[0].position;
        IntVector2 position2 = poster.textData[1].position;
        position1.z = titleHeight;
        position2.z = descHeight;
        poster.textData[0].position = position1;
        poster.textData[1].position = position2;
        poster.textData[1].textKey = activityDesc;
        return container;
    }

    public static PosterObject SetChalkboard(this ChalkboardBuilderFunction func, PosterObject poster)
    {
        WeightedPosterObject[] setTo = new WeightedPosterObject[1];
        WeightedPosterObject[] weightedPosterObjectArray = setTo;
        WeightedPosterObject weightedPosterObject = new()
        {
            selection = poster,
            weight = 100
        };
        weightedPosterObjectArray[0] = weightedPosterObject;
        ((object)func).ReflectionSetVariable("chalkBoards", (object)setTo);
        return poster;
    }

    public static PosterObject GetChalkboard(this ChalkboardBuilderFunction func)
    {
        return ((WeightedPosterObject[])((object)func).ReflectionGetVariable("chalkBoards"))[0].selection;
    }

    public static GameObject Instantiate(this GameObject original)
    {
        return Object.Instantiate(original);
    }

    public static Material CreateMapMaterial(string name, Texture2D mapBg)
    {
        Material mapMat = new(AssetHelper.LoadAsset<Material>("MapTile_Standard"));
        mapMat.SetTexture("_MapBackground", mapBg);
        mapMat.shaderKeywords = ["_KEYMAPSHOWBACKGROUND_ON"];
        mapMat.name = name;
        return mapMat;
    }

    public static Animator CreateActivityWallSign(string name, Sprite right, Sprite left)
    {
        Animator doorSign = GameObject.Instantiate(AssetHelper.LoadAsset<Animator>("ActivityExteriorSign_MathMachine"));
        doorSign.gameObject.ConvertToPrefab(true);
        doorSign.name = name;
        SpriteRenderer[] spriteRenderers = doorSign.GetComponentsInChildren<SpriteRenderer>();
        spriteRenderers[0].sprite = right;
        spriteRenderers[1].sprite = left;
        return doorSign;
    }

    public static T CreateEntity<T>(EntityBuilder builder, int variant = 1) where T : MonoBehaviour, IPrefab
    {
        Entity entity = builder.Build();

        T prefabComponent = entity.gameObject.AddComponent<T>();
        prefabComponent.InitializePrefab(variant);

        ObjectCache.Entities.Add(entity.name, entity);

        return prefabComponent;
    }

    public static void LoadRoom(out ExtendedRoomAsset asset, string path, bool keepTextures, float windowChance = 0f, WindowObject @object = null, bool addPadding = false)
    {
        asset = null;
        string ok = AssetLoader.GetModPath(ExtendedPlugin.Instance);
        string pather = Path.Combine(ok, path);
        if (!File.Exists(pather))
        {
            throw new DirectoryNotFoundException($"{pather} could not be found.");
        }

        using BinaryReader reader = new(File.OpenRead(pather));
        BaldiRoomAsset formatAsset = BaldiRoomAsset.Read(reader);
        asset = LevelImporter.CreateRoomAsset(formatAsset, addPadding);
        asset.keepTextures = keepTextures;
        if (windowChance != 0f)
            asset.windowChance = windowChance;
        if (asset.windowObject != null)
            asset.windowObject = @object;
    }

    public static ItemObject CreateItem<T>(string nameKey, string descKey, string enumName,
           string smallSpriteKey, string largeSpriteKey, int generatorCost, int price,
           ItemFlags flags = ItemFlags.None, string[] tags = null, ItemMetaData itemMeta = null, int variant = 1) where T : Item
    {
        tags ??= [];
        bool isGenericItem = !flags.HasFlag(ItemFlags.MultipleUse) || (itemMeta == null && flags.HasFlag(ItemFlags.MultipleUse));

        ItemBuilder itemBuilder = new ItemBuilder(ExtendedPlugin.Instance.Info)
            .SetNameAndDescription(nameKey, descKey)
            .SetEnum(enumName)
            .SetSprites(AssetCache.sprites[smallSpriteKey], AssetCache.sprites[largeSpriteKey])
            .SetGeneratorCost(generatorCost)
            .SetShopPrice(price)
            .SetItemComponent<T>();

        if (itemMeta == null) itemBuilder.SetMeta(flags, tags);
        else itemBuilder.SetMeta(itemMeta);

        ItemObject itemObject = itemBuilder.Build();

        T item = (T)itemObject.item;

        if (item is IPrefab prefab)
        {
            prefab.InitializePrefab(variant);
        }

        if (isGenericItem)
        {
            ObjectCache.ItemObjects.Add(enumName, itemObject);
        }

        return itemObject;
    }

    public static PosterObject CreatePosterObject(string key, Texture2D tex, PosterTextData[] data)
    {
        PosterObject poster = ObjectCreators.CreatePosterObject(tex, data);
        ObjectCache.Posters.Add(key, poster);
        return poster;
    }

    public static T CreateStructureBuilder<T>(string name, string key, int variant = 1) where T : StructureBuilder
    {
        GameObject obj = new(name);
        obj.ConvertToPrefab(true);
        T component = obj.AddComponent<T>();
        if (component is IPrefab prefab)
        {
            prefab.InitializePrefab(variant);
        }
        ObjectCache.Structures.Add(key, component);
        return component;
    }

    public static RoomFunctionContainer CreateHighCeilingRoomFunctionContainer(string name, Texture2D wallTextureBecauseFinalLayerShouldBeReplaced, Texture2D ceiling, bool keepAmbience = true)
    {
        RoomFunctionContainer container = Object.Instantiate<RoomFunctionContainer>(AssetHelper.LoadAsset<RoomFunctionContainer>("CafeteriaRoomFunction"));
        container.gameObject.ConvertToPrefab(true);
        container.name = name;
        List<RoomFunction> functions = AccessTools.Field(typeof(RoomFunctionContainer), "functions").GetValue(container) as List<RoomFunction>;
        NanaPeelRoomFunction nana = container.GetComponent<NanaPeelRoomFunction>();
        if (nana != null)
        {
            functions.Remove(nana);
            Object.Destroy(nana);
        }

        if (!keepAmbience)
        {
            AmbienceRoomFunction ambience = container.GetComponent<AmbienceRoomFunction>();
            if (ambience != null)
            {
                functions.Remove(ambience);
                Object.Destroy(ambience);
            }
        }

        Material standard = AssetHelper.LoadAsset<Material>("WhiteBricksSmall");

        Transform _top = container.transform.Find("Skybox_Top");
        if (_top)
        {
            MeshRenderer[] renderers = _top.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer mesh in renderers)
            {
                string matString = mesh.sharedMaterial?.name;

                if (matString == "BlackTexture")
                {
                    Material big = new(mesh.sharedMaterial)
                    {
                        mainTexture = ceiling
                    };
                    big.SetColor("_TextureColor", new(1f, 1f, 1f, 1f));
                    mesh.material = big;
                    continue;
                }

                if (matString == "WallFade")
                {
                    Material replace = new(standard)
                    {
                        mainTexture = wallTextureBecauseFinalLayerShouldBeReplaced
                    };

                    mesh.material = replace;
                    replace.SetColor("_TextureColor", new(1f, 1f, 1f, 1f));
                    replace.SetTexture("_LightMap", Texture2D.whiteTexture);
                    continue;
                }
            }
        }

        return container;
    }

    public static Canvas CreateCanvas(bool setGlobalCam, float planeDistance = 0.31f)
    {
        GameObject @object = new("Canvas")
        {
            layer = LayerMask.NameToLayer("UI")
        };
        Canvas canvas = @object.AddComponent<Canvas>();
        CanvasScaler scaler = @object.AddComponent<CanvasScaler>();
        @object.AddComponent<GraphicRaycaster>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
        scaler.referencePixelsPerUnit = 1f;
        scaler.referenceResolution = new(480f, 360f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.scaleFactor = 1f;
        Traverse.Create(@object.AddComponent<global::PlaneDistance>()).Field("planeDistance").SetValue((object)planeDistance);
        canvas.planeDistance = planeDistance;
        if (setGlobalCam) canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
        if (canvas.worldCamera is null) return null;
        return canvas;
    }

    public static T CreateNewSticker<T>(StickerBuilder<T> builder, int variant = 1) where T : ExtendedStickerData, IPrefab, new()
    {
        T result = builder.Build();
        result.InitializePrefab(variant);
        return result;
    }

    public static SodaMachine CreateVendingMachine(
    string name,
    ItemObject requiredItem,
    Material face,
    Material faceOut,
    ItemObject item,
    int uses = 1,
    WeightedItemObject[] potentialItems = null) //straight outta advanced with some modifications sorry
    {
        SodaMachine instance = Object.Instantiate(AssetHelper.LoadAsset<SodaMachine>("ZestyMachine"));
        instance.gameObject.name = name;
        instance.gameObject.ConvertToPrefab(true);
        MeshRenderer component = instance.GetComponent<MeshRenderer>();
        Material[] materials = component.materials;
        materials[1] = face;
        component.materials = materials;
        Traverse.Create(instance).Field(nameof(requiredItem)).SetValue(requiredItem);
        Traverse.Create(instance).Field(nameof(item)).SetValue(item);
        Traverse.Create(instance).Field("meshRenderer").SetValue(component);
        Traverse.Create(instance).Field("outOfStockMat").SetValue(faceOut);
        Traverse.Create(instance).Field("usesLeft").SetValue(uses);
        if (potentialItems != null)
            Traverse.Create(instance).Field(nameof(potentialItems)).SetValue(potentialItems);
        ObjectCache.Objects.Add(name, instance.gameObject);
        return instance;
    }

    public static Material CreateMats(string key, string baseMatName, Texture2D tex)
    {
        AssetCache.mats.Add(key, new(AssetCache.mats[baseMatName]));
        AssetCache.mats[key].mainTexture = tex;
        return AssetCache.mats[key: key];
    }

    public static TTarget CreateButton<TSource, TTarget>(string name, GameObject sourcePre, int var = 1) where TSource : GameButtonBase where TTarget : TSource
    {
        GameObject @object = Object.Instantiate(sourcePre);
        @object.ConvertToPrefab(true);
        @object.name = name;
        @object.SwapComponent<TSource, TTarget>();
        TTarget component = @object.GetComponent<TTarget>();
        if (component is IPrefab prefab)
        {
            prefab.InitializePrefab(variant: var);
        }
        ObjectCache.Objects.Add(@object.name, @object);
        return component;
    }
}
