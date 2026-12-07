using System;
using System.Collections.Generic;

namespace FermGame.Core
{
    public enum ItemKind
    {
        Crop,
        AnimalProduct,
        Crafted,
        Feed
    }

    public enum StorageType
    {
        Silo,
        Barn
    }

    public sealed class ItemDef
    {
        public string Id;
        public string Name;
        public ItemKind Kind;
        public StorageType Storage;
        public int SellPrice;
        public string ColorHex;
    }

    public sealed class CropDef
    {
        public string Id;
        public string Name;
        public int UnlockLevel;
        public int GrowSeconds;
        public int SellPrice;
        public int Xp;
        public int Yield;
        public string ColorHex;
    }

    public sealed class AnimalDef
    {
        public string Id;
        public string Name;
        public int UnlockLevel;
        public string FeedItemId;
        public int FeedCount;
        public string ProductItemId;
        public int ProduceSeconds;
        public int Xp;
        public string ColorHex;
    }

    public sealed class RecipeDef
    {
        public string Id;
        public string BuildingId;
        public string Name;
        public int UnlockLevel;
        public List<ItemStack> Inputs = new List<ItemStack>();
        public string OutputItemId;
        public int OutputCount;
        public int Seconds;
        public int Xp;
    }

    public sealed class BuildingDef
    {
        public string Id;
        public string Name;
        public int UnlockLevel;
        public int Cost;
        public int Slots;
        public List<RecipeDef> Recipes = new List<RecipeDef>();
        public string ColorHex;
    }

    public static class GameCatalog
    {
        public const int StartingCoins = 200;
        public const int StartingPlots = 6;
        public const int StartingSiloCapacity = 50;
        public const int StartingBarnCapacity = 50;
        public const int MaxLevel = 30;
        public const int OfflineCapHours = 72;

        public static readonly Dictionary<string, ItemDef> Items = new Dictionary<string, ItemDef>();
        public static readonly Dictionary<string, CropDef> Crops = new Dictionary<string, CropDef>();
        public static readonly Dictionary<string, AnimalDef> Animals = new Dictionary<string, AnimalDef>();
        public static readonly Dictionary<string, BuildingDef> Buildings = new Dictionary<string, BuildingDef>();
        public static readonly Dictionary<string, RecipeDef> Recipes = new Dictionary<string, RecipeDef>();
        public static readonly List<CropDef> CropList = new List<CropDef>();
        public static readonly List<AnimalDef> AnimalList = new List<AnimalDef>();
        public static readonly List<BuildingDef> BuildingList = new List<BuildingDef>();

        static GameCatalog()
        {
            AddItem(ItemIds.Wheat, "Wheat", ItemKind.Crop, StorageType.Silo, 3, "#E8C36A");
            AddItem(ItemIds.Corn, "Corn", ItemKind.Crop, StorageType.Silo, 7, "#F2D24B");
            AddItem(ItemIds.Carrot, "Carrot", ItemKind.Crop, StorageType.Silo, 7, "#F08A3C");
            AddItem(ItemIds.Soybean, "Soybean", ItemKind.Crop, StorageType.Silo, 11, "#9BC46A");
            AddItem(ItemIds.Sugarcane, "Sugarcane", ItemKind.Crop, StorageType.Silo, 14, "#7FBF6A");
            AddItem(ItemIds.Pumpkin, "Pumpkin", ItemKind.Crop, StorageType.Silo, 32, "#E8892E");

            AddItem(ItemIds.Egg, "Egg", ItemKind.AnimalProduct, StorageType.Barn, 10, "#F4E7C3");
            AddItem(ItemIds.Milk, "Milk", ItemKind.AnimalProduct, StorageType.Barn, 25, "#F5F5F0");
            AddItem(ItemIds.Bacon, "Bacon", ItemKind.AnimalProduct, StorageType.Barn, 60, "#D96A6A");
            AddItem(ItemIds.Feed, "Feed", ItemKind.Feed, StorageType.Barn, 2, "#C9A15B");
            AddItem(ItemIds.Bread, "Bread", ItemKind.Crafted, StorageType.Barn, 12, "#D8A55B");
            AddItem(ItemIds.Cream, "Cream", ItemKind.Crafted, StorageType.Barn, 40, "#FFF4D6");
            AddItem(ItemIds.Sugar, "Sugar", ItemKind.Crafted, StorageType.Barn, 35, "#F2F2F2");

            AddCrop(CropIds.Wheat, "Wheat", 1, 120, 3, 1, 2, "#E8C36A");
            AddCrop(CropIds.Corn, "Corn", 1, 300, 7, 1, 2, "#F2D24B");
            AddCrop(CropIds.Carrot, "Carrot", 2, 600, 7, 2, 2, "#F08A3C");
            AddCrop(CropIds.Soybean, "Soybean", 2, 1200, 11, 2, 2, "#9BC46A");
            AddCrop(CropIds.Sugarcane, "Sugarcane", 3, 1800, 14, 3, 2, "#7FBF6A");
            AddCrop(CropIds.Pumpkin, "Pumpkin", 4, 10800, 32, 6, 2, "#E8892E");

            AddAnimal(AnimalIds.Chicken, "Chicken", 1, ItemIds.Wheat, 2, ItemIds.Egg, 600, 3, "#F5F0E1");
            AddAnimal(AnimalIds.Cow, "Cow", 2, ItemIds.Wheat, 3, ItemIds.Milk, 3600, 8, "#EDEDE8");
            AddAnimal(AnimalIds.Pig, "Pig", 3, ItemIds.Carrot, 3, ItemIds.Bacon, 14400, 20, "#E7A0A8");

            var feedMill = AddBuilding(BuildingIds.FeedMill, "Feed Mill", 1, 0, 2, "#B98B5A");
            var bakery = AddBuilding(BuildingIds.Bakery, "Bakery", 1, 0, 2, "#D6A05E");
            var dairy = AddBuilding(BuildingIds.Dairy, "Dairy", 2, 100, 2, "#E8E2D4");
            var sugarMill = AddBuilding(BuildingIds.SugarMill, "Sugar Mill", 3, 150, 2, "#C9B38A");

            AddRecipe(RecipeIds.Feed, feedMill, "Animal Feed", 1, new[] { (ItemIds.Wheat, 2) }, ItemIds.Feed, 3, 30, 2);
            AddRecipe(RecipeIds.Bread, bakery, "Bread", 1, new[] { (ItemIds.Wheat, 2) }, ItemIds.Bread, 1, 60, 3);
            AddRecipe(RecipeIds.Cream, dairy, "Cream", 2, new[] { (ItemIds.Milk, 1) }, ItemIds.Cream, 1, 120, 5);
            AddRecipe(RecipeIds.Sugar, sugarMill, "Sugar", 3, new[] { (ItemIds.Sugarcane, 2) }, ItemIds.Sugar, 1, 180, 6);
        }

        private static void AddItem(string id, string name, ItemKind kind, StorageType storage, int sellPrice, string colorHex)
        {
            Items[id] = new ItemDef
            {
                Id = id,
                Name = name,
                Kind = kind,
                Storage = storage,
                SellPrice = sellPrice,
                ColorHex = colorHex
            };
        }

        private static void AddCrop(string id, string name, int unlockLevel, int growSeconds, int sellPrice, int xp, int yield, string colorHex)
        {
            var def = new CropDef
            {
                Id = id,
                Name = name,
                UnlockLevel = unlockLevel,
                GrowSeconds = growSeconds,
                SellPrice = sellPrice,
                Xp = xp,
                Yield = yield,
                ColorHex = colorHex
            };
            Crops[id] = def;
            CropList.Add(def);
        }

        private static void AddAnimal(string id, string name, int unlockLevel, string feedItemId, int feedCount, string productItemId, int produceSeconds, int xp, string colorHex)
        {
            var def = new AnimalDef
            {
                Id = id,
                Name = name,
                UnlockLevel = unlockLevel,
                FeedItemId = feedItemId,
                FeedCount = feedCount,
                ProductItemId = productItemId,
                ProduceSeconds = produceSeconds,
                Xp = xp,
                ColorHex = colorHex
            };
            Animals[id] = def;
            AnimalList.Add(def);
        }

        private static BuildingDef AddBuilding(string id, string name, int unlockLevel, int cost, int slots, string colorHex)
        {
            var def = new BuildingDef
            {
                Id = id,
                Name = name,
                UnlockLevel = unlockLevel,
                Cost = cost,
                Slots = slots,
                ColorHex = colorHex
            };
            Buildings[id] = def;
            BuildingList.Add(def);
            return def;
        }

        private static void AddRecipe(string id, BuildingDef building, string name, int unlockLevel, (string itemId, int count)[] inputs, string outputItemId, int outputCount, int seconds, int xp)
        {
            var recipe = new RecipeDef
            {
                Id = id,
                BuildingId = building.Id,
                Name = name,
                UnlockLevel = unlockLevel,
                OutputItemId = outputItemId,
                OutputCount = outputCount,
                Seconds = seconds,
                Xp = xp
            };

            foreach (var input in inputs)
            {
                recipe.Inputs.Add(new ItemStack { ItemId = input.itemId, Count = input.count });
            }

            Recipes[id] = recipe;
            building.Recipes.Add(recipe);
        }

        public static int XpToNext(int level)
        {
            return 20 + (level - 1) * 15;
        }

        public static int PlotCost(int currentPlotCount)
        {
            return 50 + Math.Max(0, currentPlotCount - StartingPlots) * 25;
        }

        public static string ItemName(string itemId)
        {
            return Items.TryGetValue(itemId, out var def) ? def.Name : itemId;
        }

        public static int SellPrice(string itemId)
        {
            return Items.TryGetValue(itemId, out var def) ? def.SellPrice : 0;
        }

        public static StorageType StorageOf(string itemId)
        {
            return Items.TryGetValue(itemId, out var def) ? def.Storage : StorageType.Barn;
        }

        public static bool IsCrop(string itemId)
        {
            return Items.TryGetValue(itemId, out var def) && def.Kind == ItemKind.Crop;
        }
    }
}
