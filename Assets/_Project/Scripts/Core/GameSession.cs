using System;
using System.Collections.Generic;
using System.Linq;

namespace FermGame.Core
{
    /// <summary>
    /// Pure gameplay state and rules. No UnityEngine dependency, so EditMode tests are fast.
    /// </summary>
    public sealed class GameSession
    {
        public const int MaxPlots = 24;
        public const int OrderCount = 3;

        public SaveData Data { get; }
        public IGameClock Clock { get; }
        public event Action Changed;
        public event Action<string> Message;
        public event Action<string> Sound;

        private readonly Random _random;

        public long NowMs => Clock.NowMs;

        public int TutorialStep => Data.TutorialStep;
        public bool TutorialComplete => Data.TutorialStep >= 7;

        public string TutorialText
        {
            get
            {
                switch (Data.TutorialStep)
                {
                    case 0: return "Tap a field to plant Wheat.";
                    case 1: return "Wheat is growing. Wait 2 minutes, then tap the field.";
                    case 2: return "Tap Sell and sell 1 Wheat for coins.";
                    case 3: return "Open Orders and check the truck. Or feed a chicken.";
                    case 4: return "Tap a chicken to feed it 2 Wheat.";
                    case 5: return "Wait 10 minutes, then tap the chicken to collect the egg.";
                    case 6: return "Buy a field for 50 coins. Tap Buy Field.";
                    default: return "Plant crops, feed animals, produce goods, deliver orders.";
                }
            }
        }

        public void NotifyOrdersOpened()
        {
            TryAdvanceTutorial(3);
        }

        private void TryAdvanceTutorial(int expectedStep)
        {
            if (Data.TutorialStep != expectedStep) return;
            Data.TutorialStep++;
            Emit();
            Toast("Tutorial: " + TutorialText);
        }

        public GameSession(SaveData data, IGameClock clock, int randomSeed = 0)
        {
            Data = data ?? new SaveData();
            Clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _random = randomSeed == 0
                ? new Random(unchecked(Environment.TickCount ^ (Data.DeviceId ?? string.Empty).GetHashCode()))
                : new Random(randomSeed);

            Normalize();
            EnsureUnlockedContent();
            FillOrders();
        }

        private void Normalize()
        {
            if (Data.Version <= 0) Data.Version = 1;
            if (string.IsNullOrEmpty(Data.DeviceId)) Data.DeviceId = Guid.NewGuid().ToString("N");
            if (Data.CreatedUtcMs <= 0) Data.CreatedUtcMs = NowMs;
            if (Data.MaxPlots < GameCatalog.StartingPlots) Data.MaxPlots = GameCatalog.StartingPlots;
            if (Data.SiloCapacity <= 0) Data.SiloCapacity = GameCatalog.StartingSiloCapacity;
            if (Data.BarnCapacity <= 0) Data.BarnCapacity = GameCatalog.StartingBarnCapacity;
            if (Data.Level < 1) Data.Level = 1;
            if (Data.Coins < 0) Data.Coins = 0;
            Data.TutorialStep = Math.Clamp(Data.TutorialStep, 0, 7);

            Data.Inventory ??= new List<ItemStack>();
            Data.Plots ??= new List<PlotState>();
            Data.Animals ??= new List<AnimalState>();
            Data.Buildings ??= new List<BuildingState>();
            Data.Orders ??= new List<OrderState>();

            Data.Inventory.RemoveAll(stack => stack == null || string.IsNullOrEmpty(stack.ItemId) || stack.Count <= 0);
            foreach (var stack in Data.Inventory)
            {
                if (!GameCatalog.Items.ContainsKey(stack.ItemId)) stack.Count = 0;
            }
            Data.Inventory.RemoveAll(stack => stack.Count <= 0);

            var byIndex = new Dictionary<int, PlotState>();
            foreach (var plot in Data.Plots)
            {
                if (plot == null) continue;
                if (plot.Index < 0 || plot.Index >= Data.MaxPlots) continue;
                byIndex[plot.Index] = plot;
            }

            Data.Plots.Clear();
            for (int i = 0; i < Data.MaxPlots; i++)
            {
                if (!byIndex.TryGetValue(i, out var plot))
                {
                    plot = new PlotState { Index = i };
                }
                Data.Plots.Add(plot);
            }

            Data.Buildings.RemoveAll(building => building == null || string.IsNullOrEmpty(building.TypeId));
            foreach (var building in Data.Buildings)
            {
                building.Jobs ??= new List<JobState>();
                building.Jobs.RemoveAll(job => job == null || string.IsNullOrEmpty(job.RecipeId));
            }

            Data.Animals.RemoveAll(animal => animal == null || string.IsNullOrEmpty(animal.TypeId));
            Data.Orders.RemoveAll(order => order == null || order.Items == null || order.Items.Count == 0);
        }

        public void Tick()
        {
            bool changed = false;
            for (int i = 0; i < Data.Orders.Count; i++)
            {
                if (Data.Orders[i].ExpiresAtMs > 0 && NowMs >= Data.Orders[i].ExpiresAtMs)
                {
                    Data.Orders[i] = CreateOrder();
                    changed = true;
                }
            }

            if (Data.Orders.Count < OrderCount)
            {
                FillOrders();
                changed = true;
            }

            if (changed) Emit();
        }

        private void EnsureUnlockedContent()
        {
            bool changed = false;

            foreach (var def in GameCatalog.AnimalList)
            {
                if (Data.Level < def.UnlockLevel) continue;
                int desired = def.Id == AnimalIds.Chicken ? 2 : 1;
                int existing = Data.Animals.Count(a => a.TypeId == def.Id);
                for (int i = existing; i < desired; i++)
                {
                    Data.Animals.Add(new AnimalState
                    {
                        Id = def.Id + "_" + i,
                        TypeId = def.Id,
                        HasProduct = false,
                        ReadyAtMs = 0
                    });
                    changed = true;
                }
            }

            foreach (var def in GameCatalog.BuildingList)
            {
                if (Data.Level < def.UnlockLevel) continue;
                if (Data.Buildings.Any(b => b.TypeId == def.Id)) continue;
                Data.Buildings.Add(new BuildingState
                {
                    Id = def.Id,
                    TypeId = def.Id,
                    Jobs = new List<JobState>()
                });
                changed = true;
            }

            while (Data.Plots.Count < Data.MaxPlots)
            {
                Data.Plots.Add(new PlotState { Index = Data.Plots.Count });
                changed = true;
            }

            if (changed) Emit();
        }

        public int Count(string itemId)
        {
            int total = 0;
            foreach (var stack in Data.Inventory)
            {
                if (stack.ItemId == itemId) total += stack.Count;
            }
            return total;
        }

        public int StorageUsed(StorageType type)
        {
            int total = 0;
            foreach (var stack in Data.Inventory)
            {
                if (GameCatalog.StorageOf(stack.ItemId) == type) total += stack.Count;
            }
            return total;
        }

        public int StorageCapacity(StorageType type)
        {
            return type == StorageType.Silo ? Data.SiloCapacity : Data.BarnCapacity;
        }

        public bool CanAdd(string itemId, int count)
        {
            if (count <= 0) return true;
            var storage = GameCatalog.StorageOf(itemId);
            return StorageUsed(storage) + count <= StorageCapacity(storage);
        }

        public bool TryAdd(string itemId, int count)
        {
            if (count <= 0) return true;
            if (!GameCatalog.Items.ContainsKey(itemId)) return false;
            if (!CanAdd(itemId, count)) return false;

            AddUnsafe(itemId, count);
            Emit();
            return true;
        }

        private void AddUnsafe(string itemId, int count)
        {
            foreach (var stack in Data.Inventory)
            {
                if (stack.ItemId != itemId) continue;
                stack.Count += count;
                return;
            }

            Data.Inventory.Add(new ItemStack { ItemId = itemId, Count = count });
        }

        public bool TryRemove(string itemId, int count)
        {
            if (count <= 0) return true;
            if (Count(itemId) < count) return false;

            int left = count;
            for (int i = Data.Inventory.Count - 1; i >= 0 && left > 0; i--)
            {
                var stack = Data.Inventory[i];
                if (stack.ItemId != itemId) continue;
                int take = Math.Min(stack.Count, left);
                stack.Count -= take;
                left -= take;
                if (stack.Count <= 0) Data.Inventory.RemoveAt(i);
            }

            Emit();
            return true;
        }

        public bool TryPlant(int plotIndex, string cropId, out string error)
        {
            error = null;
            if (plotIndex < 0 || plotIndex >= Data.Plots.Count)
            {
                error = "Field not found.";
                return false;
            }

            var plot = Data.Plots[plotIndex];
            if (!plot.IsEmpty)
            {
                error = "Field is already planted.";
                return false;
            }

            if (!GameCatalog.Crops.TryGetValue(cropId, out var crop))
            {
                error = "Unknown crop.";
                return false;
            }

            if (Data.Level < crop.UnlockLevel)
            {
                error = $"{crop.Name} unlocks at level {crop.UnlockLevel}.";
                return false;
            }

            if (Count(cropId) <= 0)
            {
                error = $"No {crop.Name} seeds. Harvest or buy some first.";
                return false;
            }

            TryRemove(cropId, 1);
            long now = NowMs;
            plot.CropId = cropId;
            plot.PlantedAtMs = now;
            plot.ReadyAtMs = now + crop.GrowSeconds * 1000L;
            TryAdvanceTutorial(0);
            PlaySound("plant");
            Emit();
            return true;
        }

        public bool IsPlotReady(PlotState plot)
        {
            return plot != null && !plot.IsEmpty && NowMs >= plot.ReadyAtMs;
        }

        public float PlotProgress(PlotState plot)
        {
            if (plot == null || plot.IsEmpty) return 0f;
            long duration = plot.ReadyAtMs - plot.PlantedAtMs;
            if (duration <= 0) return 1f;
            return Math.Clamp((float)(NowMs - plot.PlantedAtMs) / duration, 0f, 1f);
        }

        public bool TryHarvest(int plotIndex, out string error)
        {
            error = null;
            if (plotIndex < 0 || plotIndex >= Data.Plots.Count)
            {
                error = "Field not found.";
                return false;
            }

            var plot = Data.Plots[plotIndex];
            if (plot.IsEmpty)
            {
                error = "Field is empty.";
                return false;
            }

            if (!IsPlotReady(plot))
            {
                error = "Crop is still growing.";
                return false;
            }

            if (!GameCatalog.Crops.TryGetValue(plot.CropId, out var crop))
            {
                plot.CropId = null;
                Emit();
                return false;
            }

            if (!CanAdd(crop.Id, crop.Yield))
            {
                error = "Silo is full.";
                return false;
            }

            AddUnsafe(crop.Id, crop.Yield);
            plot.CropId = null;
            plot.PlantedAtMs = 0;
            plot.ReadyAtMs = 0;
            AddXp(crop.Xp);
            TryAdvanceTutorial(1);
            PlaySound("harvest");
            Emit();
            return true;
        }

        public bool TryFeedAnimal(string animalId, out string error)
        {
            error = null;
            var animal = Data.Animals.FirstOrDefault(a => a.Id == animalId);
            if (animal == null)
            {
                error = "Animal not found.";
                return false;
            }

            if (animal.HasProduct)
            {
                error = "Animal is already producing.";
                return false;
            }

            if (!GameCatalog.Animals.TryGetValue(animal.TypeId, out var def))
            {
                error = "Unknown animal.";
                return false;
            }

            if (Count(def.FeedItemId) < def.FeedCount)
            {
                error = $"Need {def.FeedCount} {GameCatalog.ItemName(def.FeedItemId)}.";
                return false;
            }

            TryRemove(def.FeedItemId, def.FeedCount);
            animal.HasProduct = true;
            animal.ReadyAtMs = NowMs + def.ProduceSeconds * 1000L;
            if (Data.TutorialStep == 3) Data.TutorialStep = 4;
            TryAdvanceTutorial(4);
            PlaySound("feed");
            Emit();
            return true;
        }

        public bool IsAnimalReady(AnimalState animal)
        {
            return animal != null && animal.HasProduct && NowMs >= animal.ReadyAtMs;
        }

        public float AnimalProgress(AnimalState animal)
        {
            if (animal == null || !animal.HasProduct) return 0f;
            long duration = animal.ReadyAtMs - (animal.ReadyAtMs - GameCatalog.Animals[animal.TypeId].ProduceSeconds * 1000L);
            if (duration <= 0) return 1f;
            long started = animal.ReadyAtMs - GameCatalog.Animals[animal.TypeId].ProduceSeconds * 1000L;
            return Math.Clamp((float)(NowMs - started) / duration, 0f, 1f);
        }

        public bool TryCollectAnimal(string animalId, out string error)
        {
            error = null;
            var animal = Data.Animals.FirstOrDefault(a => a.Id == animalId);
            if (animal == null)
            {
                error = "Animal not found.";
                return false;
            }

            if (!animal.HasProduct)
            {
                error = "Feed the animal first.";
                return false;
            }

            if (!IsAnimalReady(animal))
            {
                error = "Product is not ready.";
                return false;
            }

            var def = GameCatalog.Animals[animal.TypeId];
            if (!CanAdd(def.ProductItemId, 1))
            {
                error = "Barn is full.";
                return false;
            }

            AddUnsafe(def.ProductItemId, 1);
            animal.HasProduct = false;
            animal.ReadyAtMs = 0;
            AddXp(def.Xp);
            TryAdvanceTutorial(5);
            PlaySound("collect");
            Emit();
            return true;
        }

        public bool TryStartRecipe(string buildingId, string recipeId, out string error)
        {
            error = null;
            var building = Data.Buildings.FirstOrDefault(b => b.Id == buildingId);
            if (building == null)
            {
                error = "Building not found.";
                return false;
            }

            if (!GameCatalog.Buildings.TryGetValue(building.TypeId, out var buildingDef))
            {
                error = "Unknown building.";
                return false;
            }

            if (!GameCatalog.Recipes.TryGetValue(recipeId, out var recipe) || recipe.BuildingId != building.TypeId)
            {
                error = "Recipe not found.";
                return false;
            }

            if (Data.Level < recipe.UnlockLevel)
            {
                error = $"Recipe unlocks at level {recipe.UnlockLevel}.";
                return false;
            }

            if (building.Jobs.Count >= buildingDef.Slots)
            {
                error = "Production queue is full.";
                return false;
            }

            foreach (var input in recipe.Inputs)
            {
                if (Count(input.ItemId) < input.Count)
                {
                    error = $"Need {input.Count} {GameCatalog.ItemName(input.ItemId)}.";
                    return false;
                }
            }

            foreach (var input in recipe.Inputs)
            {
                TryRemove(input.ItemId, input.Count);
            }

            long now = NowMs;
            building.Jobs.Add(new JobState
            {
                RecipeId = recipe.Id,
                StartMs = now,
                EndMs = now + recipe.Seconds * 1000L
            });
            PlaySound("craft");
            Emit();
            return true;
        }

        public bool TryCollectBuilding(string buildingId, out string error)
        {
            error = null;
            var building = Data.Buildings.FirstOrDefault(b => b.Id == buildingId);
            if (building == null)
            {
                error = "Building not found.";
                return false;
            }

            var completed = building.Jobs.Where(job => NowMs >= job.EndMs).ToList();
            if (completed.Count == 0)
            {
                error = "Nothing is ready yet.";
                return false;
            }

            var totals = new Dictionary<string, int>();
            foreach (var job in completed)
            {
                var recipe = GameCatalog.Recipes[job.RecipeId];
                totals.TryGetValue(recipe.OutputItemId, out int current);
                totals[recipe.OutputItemId] = current + recipe.OutputCount;
            }

            foreach (var pair in totals)
            {
                if (!CanAdd(pair.Key, pair.Value))
                {
                    error = "Barn is full.";
                    return false;
                }
            }

            int xp = 0;
            foreach (var job in completed)
            {
                var recipe = GameCatalog.Recipes[job.RecipeId];
                AddUnsafe(recipe.OutputItemId, recipe.OutputCount);
                xp += recipe.Xp;
            }

            building.Jobs.RemoveAll(job => NowMs >= job.EndMs);
            AddXp(xp);
            PlaySound("collect");
            Emit();
            return true;
        }

        public float JobProgress(JobState job)
        {
            if (job == null) return 0f;
            long duration = job.EndMs - job.StartMs;
            if (duration <= 0) return 1f;
            return Math.Clamp((float)(NowMs - job.StartMs) / duration, 0f, 1f);
        }

        public bool TryDeliverOrder(string orderId, out string error)
        {
            error = null;
            var order = Data.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
            {
                error = "Order not found.";
                return false;
            }

            foreach (var item in order.Items)
            {
                if (Count(item.ItemId) < item.Count)
                {
                    error = $"Need {item.Count} {GameCatalog.ItemName(item.ItemId)}.";
                    return false;
                }
            }

            foreach (var item in order.Items)
            {
                TryRemove(item.ItemId, item.Count);
            }

            Data.Coins += order.Coins;
            AddXp(order.Xp);
            Data.Orders.Remove(order);
            Data.Orders.Add(CreateOrder());
            PlaySound("coin");
            Emit();
            return true;
        }

        public bool TrySell(string itemId, int count, out string error)
        {
            error = null;
            if (count <= 0)
            {
                error = "Choose at least one item.";
                return false;
            }

            if (Count(itemId) < count)
            {
                error = "Not enough items.";
                return false;
            }

            int price = GameCatalog.SellPrice(itemId) * count;
            TryRemove(itemId, count);
            Data.Coins += price;
            TryAdvanceTutorial(2);
            PlaySound("coin");
            Emit();
            return true;
        }

        public bool TryBuySeed(string cropId, int count, out string error)
        {
            error = null;
            if (count <= 0)
            {
                error = "Choose at least one seed.";
                return false;
            }

            if (!GameCatalog.Crops.TryGetValue(cropId, out var crop))
            {
                error = "Unknown seed.";
                return false;
            }

            if (Data.Level < crop.UnlockLevel)
            {
                error = $"{crop.Name} unlocks at level {crop.UnlockLevel}.";
                return false;
            }

            int cost = Math.Max(2, crop.SellPrice) * count;
            if (Data.Coins < cost)
            {
                error = $"Need {cost} coins.";
                return false;
            }

            if (!CanAdd(cropId, count))
            {
                error = "Silo is full.";
                return false;
            }

            Data.Coins -= cost;
            AddUnsafe(cropId, count);
            PlaySound("coin");
            Emit();
            return true;
        }

        public bool TryBuyPlot(out string error)
        {
            error = null;
            if (Data.MaxPlots >= MaxPlots)
            {
                error = "Farm is fully expanded.";
                return false;
            }

            int cost = GameCatalog.PlotCost(Data.MaxPlots);
            if (Data.Coins < cost)
            {
                error = $"Need {cost} coins.";
                return false;
            }

            Data.Coins -= cost;
            Data.MaxPlots++;
            Data.Plots.Add(new PlotState { Index = Data.MaxPlots - 1 });
            TryAdvanceTutorial(6);
            PlaySound("coin");
            Emit();
            return true;
        }

        public void AddXp(int amount)
        {
            if (amount <= 0) return;
            Data.Xp += amount;
            int startLevel = Data.Level;
            while (Data.Level < GameCatalog.MaxLevel && Data.Xp >= GameCatalog.XpToNext(Data.Level))
            {
                Data.Xp -= GameCatalog.XpToNext(Data.Level);
                Data.Level++;
                EnsureUnlockedContent();
            }

            if (Data.Level > startLevel) PlaySound("levelup");
            if (Data.Level >= GameCatalog.MaxLevel) Data.Xp = 0;
            Emit();
        }

        public IEnumerable<CropDef> UnlockedCrops()
        {
            return GameCatalog.CropList.Where(crop => Data.Level >= crop.UnlockLevel);
        }

        public IEnumerable<AnimalDef> UnlockedAnimals()
        {
            return GameCatalog.AnimalList.Where(animal => Data.Level >= animal.UnlockLevel);
        }

        public IEnumerable<BuildingDef> UnlockedBuildings()
        {
            return GameCatalog.BuildingList.Where(building => Data.Level >= building.UnlockLevel);
        }

        private void FillOrders()
        {
            while (Data.Orders.Count < OrderCount)
            {
                Data.Orders.Add(CreateOrder());
            }
        }

        private OrderState CreateOrder()
        {
            var pool = new List<string>();
            foreach (var crop in UnlockedCrops()) pool.Add(crop.Id);
            foreach (var animal in UnlockedAnimals()) pool.Add(animal.ProductItemId);
            foreach (var building in UnlockedBuildings())
            {
                foreach (var recipe in building.Recipes)
                {
                    if (Data.Level >= recipe.UnlockLevel) pool.Add(recipe.OutputItemId);
                }
            }

            pool = pool.Distinct().ToList();
            if (pool.Count == 0) pool.Add(ItemIds.Wheat);

            int itemCount = Math.Min(pool.Count, _random.Next(2, 4));
            var chosen = new List<string>();
            while (chosen.Count < itemCount)
            {
                string candidate = pool[_random.Next(pool.Count)];
                if (!chosen.Contains(candidate)) chosen.Add(candidate);
            }

            var order = new OrderState
            {
                Id = Guid.NewGuid().ToString("N"),
                ExpiresAtMs = NowMs + 6 * 60 * 60 * 1000L
            };

            int coins = 0;
            int xp = 0;
            foreach (var itemId in chosen)
            {
                int count = _random.Next(1, 4);
                order.Items.Add(new ItemStack { ItemId = itemId, Count = count });
                coins += GameCatalog.SellPrice(itemId) * count;
                xp += count * 2;
            }

            order.Coins = Math.Max(5, (int)Math.Ceiling(coins * 1.3f));
            order.Xp = Math.Max(1, xp);
            return order;
        }

        public void Emit()
        {
            Changed?.Invoke();
        }

        public void Toast(string message)
        {
            Message?.Invoke(message);
        }

        private void PlaySound(string id)
        {
            Sound?.Invoke(id);
        }

        public static string FormatDuration(long milliseconds)
        {
            if (milliseconds <= 0) return "ready";
            long seconds = (milliseconds + 999) / 1000;
            if (seconds < 60) return seconds + "s";
            long minutes = (seconds + 59) / 60;
            if (minutes < 60) return minutes + "m";
            long hours = (minutes + 59) / 60;
            if (hours < 24) return hours + "h";
            return (hours / 24) + "d";
        }
    }
}
