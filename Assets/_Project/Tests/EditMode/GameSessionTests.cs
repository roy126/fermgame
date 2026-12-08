using System;
using System.Collections.Generic;
using System.IO;
using FermGame.Core;
using NUnit.Framework;

namespace FermGame.Tests
{
    public sealed class GameSessionTests
    {
        private static SaveData MakeSave(int level = 10)
        {
            var data = new SaveData
            {
                DeviceId = "test_device",
                Level = level,
                Coins = 1000,
                MaxPlots = 6,
                SiloCapacity = 200,
                BarnCapacity = 200
            };

            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Wheat, Count = 20 });
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Carrot, Count = 20 });
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Sugarcane, Count = 20 });
            return data;
        }

        [Test]
        public void PlantConsumesOneSeedAndHarvestYieldsTwo()
        {
            var data = MakeSave();
            var clock = new FixedGameClock(1_000_000);
            var session = new GameSession(data, clock, 1);

            int before = session.Count(ItemIds.Wheat);
            Assert.IsTrue(session.TryPlant(0, CropIds.Wheat, out string error), error);
            Assert.AreEqual(before - 1, session.Count(ItemIds.Wheat));
            Assert.IsFalse(session.TryHarvest(0, out _));

            clock.NowMs += 121_000;
            Assert.IsTrue(session.TryHarvest(0, out error), error);
            Assert.AreEqual(before + 1, session.Count(ItemIds.Wheat));
            Assert.IsTrue(data.Plots[0].IsEmpty);
        }

        [Test]
        public void FeedingChickenProducesEgg()
        {
            var data = MakeSave();
            var clock = new FixedGameClock(2_000_000);
            var session = new GameSession(data, clock, 2);

            var chicken = data.Animals.Find(a => a.TypeId == AnimalIds.Chicken);
            Assert.IsNotNull(chicken);

            Assert.IsTrue(session.TryFeedAnimal(chicken.Id, out string error), error);
            Assert.IsTrue(chicken.HasProduct);
            Assert.IsFalse(session.TryCollectAnimal(chicken.Id, out _));

            clock.NowMs += 601_000;
            Assert.IsTrue(session.TryCollectAnimal(chicken.Id, out error), error);
            Assert.AreEqual(1, session.Count(ItemIds.Egg));
            Assert.IsFalse(chicken.HasProduct);
        }

        [Test]
        public void ProductionConsumesInputsAndCollectsOutput()
        {
            var data = MakeSave();
            var clock = new FixedGameClock(3_000_000);
            var session = new GameSession(data, clock, 3);

            int wheatBefore = session.Count(ItemIds.Wheat);
            Assert.IsTrue(session.TryStartRecipe(BuildingIds.FeedMill, RecipeIds.Feed, out string error), error);
            Assert.AreEqual(wheatBefore - 2, session.Count(ItemIds.Wheat));

            clock.NowMs += 31_000;
            Assert.IsTrue(session.TryCollectBuilding(BuildingIds.FeedMill, out error), error);
            Assert.AreEqual(3, session.Count(ItemIds.Feed));
        }

        [Test]
        public void SellingAddsCoins()
        {
            var data = MakeSave();
            var session = new GameSession(data, new FixedGameClock(4_000_000), 4);

            int coinsBefore = data.Coins;
            Assert.IsTrue(session.TrySell(ItemIds.Wheat, 2, out string error), error);
            Assert.AreEqual(coinsBefore + GameCatalog.SellPrice(ItemIds.Wheat) * 2, data.Coins);
        }

        [Test]
        public void BuyingSeedSpendsCoinsAndAddsCrop()
        {
            var data = MakeSave();
            var session = new GameSession(data, new FixedGameClock(4_500_000), 6);

            int coinsBefore = data.Coins;
            int wheatBefore = session.Count(ItemIds.Wheat);
            Assert.IsTrue(session.TryBuySeed(CropIds.Wheat, 3, out string error), error);
            Assert.AreEqual(wheatBefore + 3, session.Count(ItemIds.Wheat));
            Assert.AreEqual(coinsBefore - Math.Max(2, GameCatalog.Crops[CropIds.Wheat].SellPrice) * 3, data.Coins);
        }

        [Test]
        public void TutorialAdvancesThroughCoreLoop()
        {
            var data = MakeSave();
            var clock = new FixedGameClock(4_700_000);
            var session = new GameSession(data, clock, 7);

            Assert.AreEqual(0, session.TutorialStep);
            Assert.IsTrue(session.TryPlant(0, CropIds.Wheat, out string error), error);
            Assert.AreEqual(1, session.TutorialStep);

            clock.NowMs += 121_000;
            Assert.IsTrue(session.TryHarvest(0, out error), error);
            Assert.AreEqual(2, session.TutorialStep);

            Assert.IsTrue(session.TrySell(ItemIds.Wheat, 1, out error), error);
            Assert.AreEqual(3, session.TutorialStep);

            session.NotifyOrdersOpened();
            Assert.AreEqual(4, session.TutorialStep);

            var chicken = data.Animals.Find(a => a.TypeId == AnimalIds.Chicken);
            Assert.IsTrue(session.TryFeedAnimal(chicken.Id, out error), error);
            Assert.AreEqual(5, session.TutorialStep);

            clock.NowMs += 601_000;
            Assert.IsTrue(session.TryCollectAnimal(chicken.Id, out error), error);
            Assert.AreEqual(6, session.TutorialStep);

            Assert.IsTrue(session.TryBuyPlot(out error), error);
            Assert.AreEqual(7, session.TutorialStep);
            Assert.IsTrue(session.TutorialComplete);
        }

        [Test]
        public void StorageLimitBlocksHarvest()
        {
            var data = MakeSave();
            data.SiloCapacity = 1;
            var clock = new FixedGameClock(5_000_000);
            var session = new GameSession(data, clock, 5);

            // Inventory starts above capacity in this synthetic test; clear it.
            data.Inventory.Clear();
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Wheat, Count = 1 });
            Assert.IsTrue(session.TryPlant(0, CropIds.Wheat, out string error), error);

            clock.NowMs += 121_000;
            Assert.IsFalse(session.TryHarvest(0, out string harvestError));
            Assert.AreEqual("Silo is full.", harvestError);
        }

        [Test]
        public void SaveRoundTripKeepsChecksumValid()
        {
            var data = MakeSave();
            data.Coins = 777;
            string path = Path.Combine(Path.GetTempPath(), "fermgame_test_save.json");

            try
            {
                SaveService.SaveToPath(data, path);
                var loaded = SaveService.LoadFromPath(path);
                Assert.IsNotNull(loaded);
                Assert.AreEqual(777, loaded.Coins);
                Assert.IsTrue(SaveService.VerifyChecksum(loaded));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
            }
        }
    }
}
