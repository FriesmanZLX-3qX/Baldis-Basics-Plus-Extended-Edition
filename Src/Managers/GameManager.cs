using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Game.Activities;
using BaldisBasicsPlusExtendedEdition.Helpers;
using MTM101BaldAPI;
using PlusStudioLevelLoader;
using UnityEngine;
using MTM101BaldAPI.ObjectCreation;
using BaldisBasicsPlusExtendedEdition.Game.Objects.Projectiles;
using BaldisBasicsPlusExtendedEdition.Game.Items;
using MTM101BaldAPI.Registers;
using HarmonyLib;
using BaldisBasicsPlusExtendedEdition.Game.Objects.Effects;
using System.Collections.Generic;
using BaldisBasicsPlusExtendedEdition.Generation.Data;
using BaldisBasicsPlusExtendedEdition.Game.Objects;
using BaldisBasicsPlusExtendedEdition.Game.Structures;
using System.Linq;
using BaldisBasicsPlusExtendedEdition.Game;
using BaldisBasicsPlusExtendedEdition.Game.Buttons;
using BaldisBasicsPlusExtendedEdition.Game.Stickers;
using Mono.Cecil;
namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class GameManager
{
    private static ItemObject dieItem;
    private static ExtendedRoomAsset ExtendedClass1;
    private static DieProjectile die;
    private static List<PotentialItemGenerationData> potentialItemGenerationData = [];
    private static List<PosterGenerationData> posterGenerationData = [];
    private static List<ForcedStructureGenerationData> forcedStructureGenerationData = [];
    private static List<WeightedEnvironmentObjectData> weightedEnvironmentObjectData = [];
    private static ViewerMailStickerData viewerMailSticker;
    private static List<PotentialStickerData> potentialStickerData = [];
    private static ExtendedRoomAsset ExtendedClass2;
    private static ExtendedRoomAsset ExtendedClass3;
    private static List<WeightedStructureGenerationData> weightedStructureGenerationData = [];
    internal static void Initialize()
    {
        VanillaRetriever.Initialize();
        InitializeMaterials();
        InitializeItems();
        InitializeObjects();
        InitializeRooms();
        InitializeEffects();
        InitializeEntities();
        InitializePosters();
        InitializeVideos();
        InitializeStickers();
        DeserializeData();
        GeneratorManagement.Register(ExtendedPlugin.Instance, GenerationModType.Addend, GenerateObjects);
    }

    private static void InitializeMaterials()
    {
        ObjectHelper.CreateMats("die_machine", "zestyMachine", AssetCache.textures["machine_die"]);
        ObjectHelper.CreateMats("die_machine_out", "zestyMachine", AssetCache.textures["machine_die_out"]);
    }

    private static void InitializeObjects()
    {
        #region Extended Math Machine
        MathMachine machine = Object.Instantiate(AssetHelper.LoadAsset<MathMachine>("MathMachine"));
        GameObject obj = machine.gameObject;
        obj.ConvertToPrefab(true);
        obj.name = "ExtendedMathMachine";
        ExtendedMathMachine extendedMathMachine = obj.SwapComponent<MathMachine, ExtendedMathMachine>(true);
        extendedMathMachine.InitializePrefab(1);
        ObjectCache.Objects.Add("extended_math_machine", obj);
        LevelLoaderPlugin.Instance.activityAliases.Add("ext_math_machine", (Activity)extendedMathMachine);
        #endregion

        #region Projectiles
        ObjectHelper.CreatePrefab<DieProjectile>("DieProjectile", "die_projectile");
        #endregion

        #region Basic Objects
        ObjectHelper.CreatePrefab<StarOrb>("StarOrb", "starOrbPre");
        LevelLoaderPlugin.Instance.basicObjects.Add("StarOrb", ObjectCache.Objects["starOrbPre"]);
        QMarkSpring ok = ObjectHelper.CreatePrefab<QMarkSpring>("QMarkSpring", "qMarkSpringPre");
        LevelLoaderPlugin.Instance.tileBasedObjectPrefabs.Add("qMarkSpring", (TileBasedObject)ok);
        LevelLoaderPlugin.Instance.basicObjects.Add("qMarkSpring", ObjectCache.Objects["qMarkStringPre"]);
        #endregion

        #region Structures
        ObjectHelper.CreateStructureBuilder<Structure_StarOrbSpawner>("StarOrbSpawner", "StarOrbSpawner");
        ObjectHelper.CreateStructureBuilder<Structure_QMarkSpring>("QMarkSpring", "QMarkSpring");
        #endregion

        #region Machines
        ObjectHelper.CreateVendingMachine("die_machine", ItemMetaStorage.Instance.FindByEnum(Items.Quarter).itemObjects[0], AssetCache.mats["die_machine"], AssetCache.mats["die_machine_out"], dieItem, 3);
        LevelLoaderPlugin.Instance.basicObjects.Add("die_machine", ObjectCache.Objects["die_machine"]);
        #endregion

        #region Buttons
        ObjectHelper.CreateButton<GameButton, AnonymousButton>("AnonymousButton", ObjectCache.Objects["button"]);
        ObjectHelper.CreateButton<GameLever, AnonymousButtonAsLever>("AnonymousButtonAsLever", ObjectCache.Objects["lever"]);
        ObjectHelper.CreateButton<GameValve, AnonymousButtonAsValve>("AnonymousButtonAsValve", ObjectCache.Objects["valve"]);
        #endregion
    }

    private static void InitializeItems()
    {
        dieItem = ObjectHelper.CreateItem<DieItem>("ThrowableDie_Name", "ThrowableDie_Desc", "ThrowableDie", "die_small", "die_large", 300, 600, ItemFlags.None, ["die"]);
        LevelLoaderPlugin.Instance.itemObjects.Add("throwable_die", dieItem);
    }

    private static void InitializeEntities()
    {
        die = ObjectHelper.CreateEntity<DieProjectile>(new EntityBuilder().SetName("DieProjectile").AddDefaultRenderBaseFunction(AssetCache.sprites["die_object"]).AddTrigger(1f).SetLayerCollisionMask((LayerMask)2113541));
    }

    private static void InitializePosters()
    {
        ObjectHelper.CreatePosterObject("hnt_extendedmathmachine", AssetCache.textures["poster_hnt_extendedmathmachine"], []);
        LevelLoaderPlugin.Instance.posterAliases.Add("hnt_extendedmathMachine", ObjectCache.Posters["hnt_extendedmathmachine"]);
        ObjectHelper.CreatePosterObject("txt_warning", AssetCache.textures["poster_txt_warning"], []);
        LevelLoaderPlugin.Instance.posterAliases.Add("txt_warning", ObjectCache.Posters["txt_warning"]);
    }

    private static void InitializeRooms()
    {
        #region Extended Class
        LevelLoaderPlugin.Instance.roomTextureAliases.Add("ExtendedClass_Floor", AssetCache.textures["ext_extendedclass_floor"]);
        LevelLoaderPlugin.Instance.roomTextureAliases.Add("ExtendedClass_Wall", AssetCache.textures["ext_extendedclass_wall"]);
        LevelLoaderPlugin.Instance.roomTextureAliases.Add("ExtendedClass_Ceiling", AssetCache.textures["ext_extendedclass_ceiling"]);
        StandardDoorMats extendedDoorMat = ObjectCreators.CreateDoorDataObject("ExtendedClass_DoorMats", AssetCache.textures["ext_door_open"], AssetCache.textures["ext_door_closed"], "101\nExtended", MTM101BaldAPI.UI.BaldiFonts.BoldComicSans12, ObjectHelper.extendedClassCol);
        RoomSettings Ext_Class_Settings = new(RoomCategory.Class, RoomType.Room, ObjectHelper.extendedClassCol, extendedDoorMat, ObjectHelper.CreateMapMaterial("ExtendedClassBG", AssetCache.textures["ext_class_bg"]));
        LevelLoaderPlugin.Instance.roomSettings.Add("ExtendedClass", Ext_Class_Settings);
        #endregion

        #region Old Library
        LevelLoaderPlugin.Instance.roomTextureAliases.Add("OldLibraryWall", AssetCache.textures["oldLibraryWall"]);
        RoomSettings LibrarySettings = new(RoomCategory.Special, RoomType.Room, LevelLoaderPlugin.Instance.roomSettings["library"].color, AssetHelper.LoadAsset<StandardDoorMats>("ClassDoorSet"), LevelLoaderPlugin.Instance.roomSettings["library"].mapMaterial);
        LevelLoaderPlugin.Instance.roomSettings.Add("OldLibrary", LibrarySettings);
        RoomFunctionContainer LibraryFunctionContainer = ObjectHelper.CreateHighCeilingRoomFunctionContainer("OldLibraryRoomFunction", AssetCache.textures["oldLibraryWall"], LevelLoaderPlugin.Instance.roomTextureAliases["Ceiling"]);
        SilenceRoomFunction _neededFunction = LibraryFunctionContainer.gameObject.AddComponent<SilenceRoomFunction>();
        (AccessTools.Field(typeof(RoomFunctionContainer), "functions").GetValue(LibraryFunctionContainer) as List<RoomFunction>).Add(_neededFunction);
        LevelLoaderPlugin.Instance.roomSettings["OldLibrary"].container = LibraryFunctionContainer;
        #endregion d

        #region RBPL Assignments
        ObjectHelper.LoadRoom(out ExtendedClass1, "Assets/Rooms/extendedclass_1.rbpl", true);
        ObjectHelper.LoadRoom(out ExtendedClass2, "Assets/Rooms/extendedclass_2.rbpl", true);
        ObjectHelper.LoadRoom(out ExtendedClass3, "Assets/Rooms/extendedclass_3.rbpl", true);
        #endregion
    }

    private static void InitializeStickers()
    {
        viewerMailSticker = ObjectHelper.CreateNewSticker(new StickerBuilder<ViewerMailStickerData>(ExtendedPlugin.Instance.Info)
            .SetSprite(AssetCache.sprites["viewerMailSticker"])
            .SetDuplicateOddsMultiplier(0.4f)
            .SetTags("ViewerMail")
            .SetEnum(EnumHolder.ViewerMail)
            .SetEnum("ViewerMail"));
        EnumHolder.ViewerMail = viewerMailSticker.sticker;
        ObjectCache.Stickers["ViewerMail"] = EnumHolder.ViewerMail;
        LevelLoaderPlugin.Instance.stickerAliases.Add("ViewerMail", EnumHolder.ViewerMail);
            
    }

    private static void InitializeVideos()
    {
        GameObject video1 = new("ViewerMailDoNotDestroy");
        video1.AddComponent<ViewerMailController>();
        Object.DontDestroyOnLoad(video1);
        ObjectCache.Objects.Add("viewerMailObject", video1);
    }

    private static void DeserializeData()
    {
        potentialItemGenerationData = DataLoader.LoadDirectory<PotentialItemGenerationData>("Items");
        posterGenerationData = DataLoader.LoadDirectory<PosterGenerationData>("Posters");
        forcedStructureGenerationData = DataLoader.LoadDirectory<ForcedStructureGenerationData>("Structures/Forced");
        potentialStickerData = DataLoader.LoadDirectory<PotentialStickerData>("Stickers");
        weightedEnvironmentObjectData = DataLoader.LoadDirectory<WeightedEnvironmentObjectData>("EnvironmentObjects/Weighted");
        weightedStructureGenerationData = DataLoader.LoadDirectory<WeightedStructureGenerationData>("Structures/Weighted");

    }

    private static void InitializeEffects()
    {
        BaseEffect.RegisterEffect<SpeedyEffect>();
        BaseEffect.RegisterEffect<SlowdownEffect>();
        BaseEffect.RegisterEffect<SquishEffect>();
        BaseEffect.RegisterEffect<TeleportEffect>();
        BaseEffect.RegisterEffect<FlipEffect>();
    }

    private static void GenerateObjects(string floorName, int num, SceneObject scene)
    {
        CustomLevelObject[] objects = scene.GetCustomLevelObjects();
        for (int i = 0; i < objects.Length; ++i)
            {
                CustomLevelObject level = objects[i];
                if (level.IsModifiedByMod(ExtendedPlugin.Instance.Info)) continue;
                foreach (PotentialItemGenerationData data in potentialItemGenerationData)
                {
                    if (!data.enabled || data.weight < 0) continue;
                    ItemObject itm = data.Instance;
                    if (itm is null)
                    {
                        Debug.LogWarning($"failed to load {data} because the itemObject is null.");
                        continue;
                    }
                    if (data.bannedFloors.Contains("none"))
                    {
                        level.potentialItems = level.potentialItems.AddToArray(new()
                        {
                            selection = itm,
                            weight = data.weight
                        });
                        continue;
                    }

                    else foreach (string ok in data.bannedFloors)
                    {
                        if (!floorName.StartsWith(ok))
                        {
                            level.potentialItems = level.potentialItems.AddToArray(new()
                            {
                                selection = itm,
                                weight = data.weight
                            });
                        }
                    }
                }

                foreach (PosterGenerationData data in posterGenerationData)
                {
                    if (!data.enabled || data.weight <= 0) continue;
                    if (!ObjectCache.Posters.TryGetValue(data.poster, out PosterObject poster))
                    {
                        Debug.LogWarning($"failed finding {data.poster} because it is not listed in the dictionary."); continue;
                    }
                    if (data.bannedFloors.Contains("none"))
                    {
                        level.posters = level.posters.AddToArray(new()
                        {
                            selection = poster,
                            weight = data.weight
                        });
                    continue;
                    }
                    else foreach (string real in data.bannedFloors)
                    {   
                        if (!floorName.StartsWith(real))
                        {
                            level.posters = level.posters.AddToArray(new()
                            {
                                selection = poster,
                                weight = data.weight
                            });
                        }
                }
            }

            foreach (ForcedStructureGenerationData data in forcedStructureGenerationData) ///why are you tough to beat
            {
                if (!data.enabled) continue;
                if (!ObjectCache.Structures.TryGetValue(data.prefab, out StructureBuilder builder))
                {
                    Debug.LogWarning($"failed finding {data.prefab} because it is not listed in the dictionary.");
                    continue;
                }
                if (data.bannedFloors.Contains("none"))
                {
                    level.forcedStructures = level.forcedStructures.AddToArray(new()
                    {
                        prefab = builder,
                        parameters = new()
                        {
                            minMax = [new(data.min, data.max)]
                        }
                    });
                    continue;
                }

                bool isBanned = data.bannedFloors.Any(floor => floor switch
                {
                    "Factory" => level.type == LevelType.Factory,
                    "Maintenance" => level.type == LevelType.Maintenance,
                    "Laboratory" => level.type == LevelType.Laboratory,
                    _ => floorName.StartsWith(floor)
                });

                if (!isBanned)
                {
                    level.forcedStructures = level.forcedStructures.AddToArray(new()
                    {
                        prefab = builder,
                        parameters = new()
                        {
                            minMax = [new(data.min, data.max)]
                        }
                    });
                }
            }

            foreach (WeightedStructureGenerationData data in weightedStructureGenerationData)
            {
                if (data.weight <= 0 || !data.enabled) continue;
                if (ObjectCache.Structures.TryGetValue(data.prefab, value: out StructureBuilder builder))
                {
                    Debug.LogWarning($"failed finding {data.prefab} because it is not listed in the dictionary.");
                    continue;
                }
                if (data.bannedFloors.Contains("none"))
                {
                    level.potentialStructures.AddToArray(new()
                    {
                        selection = new()
                        {
                            prefab = builder,
                            parameters = new()
                            {
                                minMax = [new(data.min, data.max)]
                            }
                        },

                        weight = data.weight
                    });
                    continue;
                }
                bool isBanned = data.bannedFloors.Any(floor => floor switch
                {
                    "Factory" => level.type == LevelType.Factory,
                    "Maintenance" => level.type == LevelType.Maintenance,
                    "Laboratory" => level.type == LevelType.Laboratory,
                    _ => floorName.StartsWith(floor)
                });
                if (!isBanned)
                {

                    level.potentialStructures.AddToArray(new()
                    {
                        selection = new()
                        {
                            prefab = builder,
                            parameters = new()
                            {
                                minMax = [new(data.min, data.max)]
                            }
                        },

                        weight = data.weight
                    });
                }
            }

            foreach (PotentialStickerData data in potentialStickerData)
            {
                if (data.weight <= 0 || !data.enabled) continue;
                if (!ObjectCache.Stickers.TryGetValue(data.Enum, out Sticker val))
                {
                    Debug.Log($"Finding for {data.Enum} failed."); continue;
                }
                scene.potentialStickers.AddToArray(new(val, data.weight));
            }

            foreach (WeightedEnvironmentObjectData data in weightedEnvironmentObjectData)
            {
                if (!data.enabled) continue;
                if (!ObjectCache.Objects.TryGetValue(data.prefab, out GameObject value))
                {
                    Debug.Log($"cannot find for {data.prefab} because it is not listed in the dictionary.");
                    continue;
                }
                StructureWithParameters target = System.Array.Find(level.forcedStructures, x => x.prefab == ObjectCache.weightedBuilder);
                if (target is null) continue;
                target.parameters.prefab = target.parameters.prefab.AddToArray(new()
                {
                    selection = value,
                    weight = data.weight
                });
            }

            scene.shopItems = scene.shopItems.AddToArray(new()
                {
                    selection = dieItem,
                    weight = 100
                });
                for (int j = 0; j < level.roomGroup.Length; j++)
                {
                    RoomGroup group = level.roomGroup[j];
                    if (group.name == RoomCategory.Class.ToString() || group.name == RoomCategory.Class.ToStringExtended())
                    {
                        if (num >= 2)
                        {
                            group.potentialRooms = group.potentialRooms.AddToArray(new()
                            {
                                selection = ExtendedClass1,
                                weight = 200
                            });
                        group.potentialRooms = group.potentialRooms.AddToArray(new()
                        {
                            selection = ExtendedClass2,
                            weight = 100
                        });
                        group.potentialRooms = group.potentialRooms.AddToArray(new()
                        {
                            selection = ExtendedClass3,
                            weight = 300
                        });
                        }
                    }
                }
                level.MarkAsModifiedByMod(ExtendedPlugin.Instance.Info);
            }
        scene.MarkAsNeverUnload();
    }
}
