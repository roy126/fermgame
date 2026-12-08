using System;
using System.Collections.Generic;

namespace FermGame.Core
{
    [Serializable]
    public class ItemStack
    {
        public string ItemId;
        public int Count;
    }

    [Serializable]
    public class PlotState
    {
        public int Index;
        public string CropId;
        public long PlantedAtMs;
        public long ReadyAtMs;

        public bool IsEmpty => string.IsNullOrEmpty(CropId);
    }

    [Serializable]
    public class AnimalState
    {
        public string Id;
        public string TypeId;
        public long ReadyAtMs;
        public bool HasProduct;
    }

    [Serializable]
    public class JobState
    {
        public string RecipeId;
        public long StartMs;
        public long EndMs;
    }

    [Serializable]
    public class BuildingState
    {
        public string Id;
        public string TypeId;
        public List<JobState> Jobs = new List<JobState>();
    }

    [Serializable]
    public class OrderState
    {
        public string Id;
        public List<ItemStack> Items = new List<ItemStack>();
        public int Coins;
        public int Xp;
        public long ExpiresAtMs;
    }

    [Serializable]
    public class SaveData
    {
        public int Version = 1;
        public string DeviceId;
        public string Checksum;
        public long LastSeenUtcMs;
        public long CreatedUtcMs;

        public int Level = 1;
        public int Xp;
        public int Coins = GameCatalog.StartingCoins;
        public int Diamonds;

        public int MaxPlots = GameCatalog.StartingPlots;
        public int SiloCapacity = GameCatalog.StartingSiloCapacity;
        public int BarnCapacity = GameCatalog.StartingBarnCapacity;
        public int TutorialStep;

        public List<ItemStack> Inventory = new List<ItemStack>();
        public List<PlotState> Plots = new List<PlotState>();
        public List<AnimalState> Animals = new List<AnimalState>();
        public List<BuildingState> Buildings = new List<BuildingState>();
        public List<OrderState> Orders = new List<OrderState>();
    }
}
