using System;
using System.Collections.Generic;
using System.Linq;
using FermGame.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FermGame.Presentation
{
    public sealed class GameHud : MonoBehaviour
    {
        private GameSession _session;
        private FarmView _farm;
        private Canvas _canvas;

        private Text _topText;
        private Text _hintText;
        private Text _toastText;
        private GameObject _toastPanel;
        private float _toastUntil;

        private RectTransform _cropBar;
        private readonly List<Button> _cropButtons = new List<Button>();
        private int _cropButtonCount = -1;

        private GameObject _ordersPanel;
        private RectTransform _ordersContent;
        private GameObject _buildingPanel;
        private Text _buildingTitle;
        private RectTransform _buildingContent;
        private string _selectedBuildingId;
        private GameObject _inventoryPanel;
        private RectTransform _inventoryContent;
        private GameObject _settingsPanel;
        private Text _soundLabel;
        private Text _musicLabel;

        private static readonly Color PanelColor = new Color(0.10f, 0.16f, 0.12f, 0.94f);
        private static readonly Color RowColor = new Color(0.16f, 0.24f, 0.18f, 0.96f);
        private static readonly Color Green = new Color(0.31f, 0.62f, 0.32f, 1f);
        private static readonly Color Orange = new Color(0.86f, 0.53f, 0.20f, 1f);
        private static readonly Color Blue = new Color(0.25f, 0.48f, 0.70f, 1f);

        public void Build(GameSession session, FarmView farm)
        {
            _session = session;
            _farm = farm;
            _farm.BuildingSelected = ShowBuilding;
            _farm.OrdersSelected = ShowOrders;

            EnsureEventSystem();
            CreateCanvas();
            CreateTopBar();
            CreateHint();
            CreateBottomBar();
            CreateToast();
            CreateOrdersPanel();
            CreateBuildingPanel();
            CreateInventoryPanel();
            CreateSettingsPanel();

            _session.Message += ShowToast;
            AudioListener.volume = PlayerPrefs.GetInt("sound", 1) == 1 ? 1f : 0f;
            Refresh();
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }

        private void CreateCanvas()
        {
            var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            _canvas = go.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        private void CreateTopBar()
        {
            var bar = UiFactory.Panel(_canvas.transform, "TopBar", PanelColor);
            UiFactory.Anchor(bar, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -118f), Vector2.zero);

            _topText = UiFactory.Label(bar, "", 30, Color.white, TextAnchor.MiddleLeft);
            UiFactory.Stretch(_topText.rectTransform, 24f);

            var settings = UiFactory.Button(bar, "Menu", ToggleMenu, Blue, 24);
            UiFactory.SetSize(settings.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(150f, 64f), new Vector2(-20f, 0f));
        }

        private void CreateHint()
        {
            var panel = UiFactory.Panel(_canvas.transform, "Hint", new Color(0f, 0f, 0f, 0.35f));
            UiFactory.Anchor(panel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -200f), new Vector2(-20f, -130f));

            _hintText = UiFactory.Label(panel, "", 24, new Color(1f, 0.96f, 0.82f), TextAnchor.MiddleCenter);
            UiFactory.Stretch(_hintText.rectTransform, 12f);
        }

        private void CreateBottomBar()
        {
            var bar = UiFactory.Panel(_canvas.transform, "BottomBar", PanelColor);
            UiFactory.Anchor(bar, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 210f));

            _cropBar = UiFactory.Panel(bar, "CropBar", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(_cropBar, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -116f), new Vector2(-16f, -12f));

            var layout = _cropBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            var actions = UiFactory.Panel(bar, "Actions", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(actions, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(16f, 14f), new Vector2(-16f, 80f));

            var actionLayout = actions.gameObject.AddComponent<HorizontalLayoutGroup>();
            actionLayout.spacing = 10f;
            actionLayout.childControlWidth = true;
            actionLayout.childControlHeight = true;
            actionLayout.childForceExpandWidth = true;
            actionLayout.childForceExpandHeight = true;

            CreateActionButton(actions, "Orders", ShowOrders, Green);
            CreateActionButton(actions, "Sell", ShowInventory, Orange);
            CreateActionButton(actions, "Buy Field", BuyPlot, Blue);
        }

        private void CreateActionButton(Transform parent, string label, Action action, Color color)
        {
            var button = UiFactory.Button(parent, label, action, color, 26);
            UiFactory.Layout(button.gameObject, 60f, 1f);
        }

        private void CreateToast()
        {
            _toastPanel = UiFactory.Panel(_canvas.transform, "Toast", new Color(0f, 0f, 0f, 0.72f)).gameObject;
            UiFactory.SetSize(_toastPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(820f, 70f), new Vector2(0f, 250f));

            _toastText = UiFactory.Label(_toastPanel.transform, "", 26, Color.white);
            UiFactory.Stretch(_toastText.rectTransform, 8f);
            _toastPanel.SetActive(false);
        }

        private void CreateOrdersPanel()
        {
            _ordersPanel = UiFactory.Panel(_canvas.transform, "OrdersPanel", PanelColor).gameObject;
            UiFactory.SetSize(_ordersPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(920f, 900f), Vector2.zero);

            var title = UiFactory.Label(_ordersPanel.transform, "Truck Orders", 40, Color.white);
            UiFactory.SetSize(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(600f, 60f), new Vector2(0f, -50f));

            var close = UiFactory.Button(_ordersPanel.transform, "X", () => _ordersPanel.SetActive(false), new Color(0.65f, 0.25f, 0.22f), 28);
            UiFactory.SetSize(close.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(70f, 60f), new Vector2(-24f, -24f));

            var content = UiFactory.Panel(_ordersPanel.transform, "Content", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(content, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 24f), new Vector2(-24f, -100f));
            _ordersContent = content;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10f;
            layout.padding = new RectOffset(6, 6, 6, 6);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            _ordersPanel.SetActive(false);
        }

        private void CreateBuildingPanel()
        {
            _buildingPanel = UiFactory.Panel(_canvas.transform, "BuildingPanel", PanelColor).gameObject;
            UiFactory.SetSize(_buildingPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(920f, 900f), Vector2.zero);

            _buildingTitle = UiFactory.Label(_buildingPanel.transform, "Building", 40, Color.white);
            UiFactory.SetSize(_buildingTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(600f, 60f), new Vector2(0f, -50f));

            var close = UiFactory.Button(_buildingPanel.transform, "X", () => _buildingPanel.SetActive(false), new Color(0.65f, 0.25f, 0.22f), 28);
            UiFactory.SetSize(close.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(70f, 60f), new Vector2(-24f, -24f));

            var content = UiFactory.Panel(_buildingPanel.transform, "Content", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(content, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 24f), new Vector2(-24f, -100f));
            _buildingContent = content;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10f;
            layout.padding = new RectOffset(6, 6, 6, 6);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            _buildingPanel.SetActive(false);
        }

        private void CreateInventoryPanel()
        {
            _inventoryPanel = UiFactory.Panel(_canvas.transform, "InventoryPanel", PanelColor).gameObject;
            UiFactory.SetSize(_inventoryPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(820f, 900f), Vector2.zero);

            var title = UiFactory.Label(_inventoryPanel.transform, "Sell Goods", 40, Color.white);
            UiFactory.SetSize(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(600f, 60f), new Vector2(0f, -50f));

            var close = UiFactory.Button(_inventoryPanel.transform, "X", () => _inventoryPanel.SetActive(false), new Color(0.65f, 0.25f, 0.22f), 28);
            UiFactory.SetSize(close.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(70f, 60f), new Vector2(-24f, -24f));

            var content = UiFactory.Panel(_inventoryPanel.transform, "Content", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(content, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 24f), new Vector2(-24f, -100f));
            _inventoryContent = content;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.padding = new RectOffset(6, 6, 6, 6);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            _inventoryPanel.SetActive(false);
        }

        private void CreateSettingsPanel()
        {
            _settingsPanel = UiFactory.Panel(_canvas.transform, "SettingsPanel", PanelColor).gameObject;
            UiFactory.SetSize(_settingsPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(720f, 650f), Vector2.zero);

            var title = UiFactory.Label(_settingsPanel.transform, "Settings", 40, Color.white);
            UiFactory.SetSize(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(600f, 60f), new Vector2(0f, -50f));

            var close = UiFactory.Button(_settingsPanel.transform, "X", () => _settingsPanel.SetActive(false), new Color(0.65f, 0.25f, 0.22f), 28);
            UiFactory.SetSize(close.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(70f, 60f), new Vector2(-24f, -24f));

            var content = UiFactory.Panel(_settingsPanel.transform, "Content", new Color(0f, 0f, 0f, 0f));
            UiFactory.Anchor(content, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(32f, 32f), new Vector2(-32f, -100f));

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 14f;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var sound = UiFactory.Button(content, SoundLabel(), ToggleSound, Blue, 26);
            UiFactory.Layout(sound.gameObject, 72f);
            _soundLabel = sound.GetComponentInChildren<Text>();

            var music = UiFactory.Button(content, MusicLabel(), ToggleMusic, Blue, 26);
            UiFactory.Layout(music.gameObject, 72f);
            _musicLabel = music.GetComponentInChildren<Text>();

            var reset = UiFactory.Button(content, "Reset Progress", ResetProgress, new Color(0.65f, 0.22f, 0.20f), 26);
            UiFactory.Layout(reset.gameObject, 72f);

            var test = UiFactory.Button(content, "Test Notification", () => NotificationService.Instance?.ScheduleTest(), Blue, 24);
            UiFactory.Layout(test.gameObject, 64f);

            var info = UiFactory.Label(content, "Offline save. Progress is stored on this device.\nFermGame 0.1.0", 22, new Color(0.85f, 0.85f, 0.75f));
            UiFactory.Layout(info.gameObject, 90f);

            _settingsPanel.SetActive(false);
        }

        private string SoundLabel() => "Sound: " + (PlayerPrefs.GetInt("sound", 1) == 1 ? "On" : "Off");
        private string MusicLabel() => "Music: " + (PlayerPrefs.GetInt("music", 1) == 1 ? "On" : "Off");

        private void ToggleSound()
        {
            int value = PlayerPrefs.GetInt("sound", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("sound", value);
            PlayerPrefs.Save();
            AudioListener.volume = value;
            if (_soundLabel != null) _soundLabel.text = SoundLabel();
        }

        private void ToggleMusic()
        {
            int value = PlayerPrefs.GetInt("music", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("music", value);
            PlayerPrefs.Save();
            if (_musicLabel != null) _musicLabel.text = MusicLabel();
        }

        private void ResetProgress()
        {
            SaveService.Delete();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ToggleMenu()
        {
            _settingsPanel.SetActive(true);
            _settingsPanel.transform.SetAsLastSibling();
        }

        public void Refresh()
        {
            if (_session == null) return;

            _topText.text = $"Lvl {_session.Data.Level}   XP {_session.Data.Xp}/{GameCatalog.XpToNext(_session.Data.Level)}"
                            + $"      Coins {_session.Data.Coins}"
                            + $"      Silo {_session.StorageUsed(StorageType.Silo)}/{_session.Data.SiloCapacity}"
                            + $"      Barn {_session.StorageUsed(StorageType.Barn)}/{_session.Data.BarnCapacity}";

            _hintText.text = BuildHint();
            RefreshCropButtons();
        }

        private string BuildHint()
        {
            if (!_session.TutorialComplete) return _session.TutorialText;

            if (_session.Data.Level <= 1 && _session.Count(ItemIds.Wheat) > 0 && _session.Data.Plots.All(p => p.IsEmpty))
            {
                return "Tap a field to plant Wheat. Wait 2 minutes. Tap again to harvest.";
            }

            if (_session.Data.Orders.Count > 0 && _session.Data.Orders.Any(o => CanDeliver(o)))
            {
                return "An order is ready. Open Orders and deliver goods for coins.";
            }

            if (_session.Data.Buildings.Any(b => b.Jobs.Any(j => _session.NowMs >= j.EndMs)))
            {
                return "Production finished. Tap a building to collect.";
            }

            if (_session.Data.Animals.Any(a => _session.IsAnimalReady(a)))
            {
                return "Animal product ready. Tap the animal to collect.";
            }

            return "Plant crops, feed animals, produce goods, deliver orders.";
        }

        private bool CanDeliver(OrderState order)
        {
            return order.Items.All(item => _session.Count(item.ItemId) >= item.Count);
        }

        private void RefreshCropButtons()
        {
            var crops = _session.UnlockedCrops().ToList();
            if (_cropButtonCount == crops.Count) return;
            _cropButtonCount = crops.Count;

            foreach (var button in _cropButtons) Destroy(button.gameObject);
            _cropButtons.Clear();

            foreach (var crop in crops)
            {
                var button = UiFactory.Button(_cropBar, $"{crop.Name}\n{crop.GrowSeconds / 60f:0.#}m", () => SelectCrop(crop.Id), Green, 22);
                UiFactory.Layout(button.gameObject, 92f, 1f);
                _cropButtons.Add(button);
            }

            if (crops.All(crop => crop.Id != _farm.SelectedCrop)) _farm.SelectedCrop = crops[0].Id;
        }

        private void SelectCrop(string cropId)
        {
            _farm.SelectedCrop = cropId;
            ShowToast("Selected " + GameCatalog.ItemName(cropId));
        }

        private void ShowOrders()
        {
            _ordersPanel.SetActive(true);
            _ordersPanel.transform.SetAsLastSibling();
            _session.NotifyOrdersOpened();
            RebuildOrders();
        }

        private void RebuildOrders()
        {
            ClearChildren(_ordersContent);

            foreach (var order in _session.Data.Orders)
            {
                var row = MakeRow(_ordersContent, 150f);
                var text = UiFactory.Label(row, BuildOrderText(order), 24, Color.white, TextAnchor.MiddleLeft);
                UiFactory.Anchor(text.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(12f, 8f), new Vector2(-220f, -8f));

                bool canDeliver = CanDeliver(order);
                var button = UiFactory.Button(row, canDeliver ? "Deliver" : "Missing", () =>
                {
                    if (!_session.TryDeliverOrder(order.Id, out string error)) _session.Toast(error);
                    RebuildOrders();
                }, canDeliver ? Green : new Color(0.35f, 0.35f, 0.35f), 24);
                button.interactable = canDeliver;
                UiFactory.SetSize(button.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(190f, 62f), new Vector2(-12f, 0f));
            }
        }

        private string BuildOrderText(OrderState order)
        {
            string items = string.Join(" + ", order.Items.Select(item => $"{GameCatalog.ItemName(item.ItemId)} x{item.Count}"));
            return $"{items}\n{order.Coins} coins   {order.Xp} XP";
        }

        private void ShowBuilding(string buildingId)
        {
            _selectedBuildingId = buildingId;
            _buildingPanel.SetActive(true);
            _buildingPanel.transform.SetAsLastSibling();
            RebuildBuilding();
        }

        private void RebuildBuilding()
        {
            ClearChildren(_buildingContent);

            var building = _session.Data.Buildings.FirstOrDefault(b => b.Id == _selectedBuildingId);
            if (building == null)
            {
                _buildingPanel.SetActive(false);
                return;
            }

            var def = GameCatalog.Buildings[building.TypeId];
            _buildingTitle.text = def.Name;

            foreach (var recipe in def.Recipes)
            {
                var row = MakeRow(_buildingContent, 120f);
                string inputs = string.Join(" + ", recipe.Inputs.Select(input => $"{GameCatalog.ItemName(input.ItemId)} x{input.Count}"));
                string text = $"{recipe.Name}\n{inputs}  ->  {GameCatalog.ItemName(recipe.OutputItemId)} x{recipe.OutputCount}   {recipe.Seconds}s";
                var label = UiFactory.Label(row, text, 22, Color.white, TextAnchor.MiddleLeft);
                UiFactory.Anchor(label.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(12f, 8f), new Vector2(-190f, -8f));

                bool unlocked = _session.Data.Level >= recipe.UnlockLevel;
                var button = UiFactory.Button(row, unlocked ? "Start" : "Lvl " + recipe.UnlockLevel, () =>
                {
                    if (!_session.TryStartRecipe(_selectedBuildingId, recipe.Id, out string error)) _session.Toast(error);
                    RebuildBuilding();
                }, unlocked ? Green : new Color(0.35f, 0.35f, 0.35f), 24);
                UiFactory.SetSize(button.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(160f, 62f), new Vector2(-12f, 0f));
            }

            if (building.Jobs.Count > 0)
            {
                var header = UiFactory.Label(_buildingContent, "Queue", 26, new Color(1f, 0.9f, 0.6f), TextAnchor.MiddleLeft);
                UiFactory.Layout(header.gameObject, 40f);

                foreach (var job in building.Jobs.ToList())
                {
                    var recipe = GameCatalog.Recipes[job.RecipeId];
                    var row = MakeRow(_buildingContent, 100f);
                    bool ready = _session.NowMs >= job.EndMs;
                    string text = ready
                        ? $"{recipe.Name}  ready"
                        : $"{recipe.Name}  {GameSession.FormatDuration(job.EndMs - _session.NowMs)}";
                    var label = UiFactory.Label(row, text, 24, ready ? new Color(1f, 0.88f, 0.4f) : Color.white, TextAnchor.MiddleLeft);
                    UiFactory.Anchor(label.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(12f, 8f), new Vector2(-12f, -8f));
                }

                var collect = UiFactory.Button(_buildingContent, "Collect All", () =>
                {
                    if (!_session.TryCollectBuilding(_selectedBuildingId, out string error)) _session.Toast(error);
                    RebuildBuilding();
                }, Orange, 26);
                UiFactory.Layout(collect.gameObject, 70f);
            }
        }

        private void ShowInventory()
        {
            _inventoryPanel.SetActive(true);
            _inventoryPanel.transform.SetAsLastSibling();
            RebuildInventory();
        }

        private void RebuildInventory()
        {
            ClearChildren(_inventoryContent);

            foreach (var stack in _session.Data.Inventory.OrderBy(stack => GameCatalog.ItemName(stack.ItemId)).ToList())
            {
                var row = MakeRow(_inventoryContent, 80f);
                var label = UiFactory.Label(row, $"{GameCatalog.ItemName(stack.ItemId)} x{stack.Count}   ({GameCatalog.SellPrice(stack.ItemId)} coins each)", 24, Color.white, TextAnchor.MiddleLeft);
                UiFactory.Anchor(label.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(12f, 8f), new Vector2(-300f, -8f));

                if (GameCatalog.IsCrop(stack.ItemId))
                {
                    var buy = UiFactory.Button(row, "Buy 1", () =>
                    {
                        if (!_session.TryBuySeed(stack.ItemId, 1, out string error)) _session.Toast(error);
                        RebuildInventory();
                    }, Blue, 22);
                    UiFactory.SetSize(buy.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(130f, 56f), new Vector2(-150f, 0f));
                }

                var button = UiFactory.Button(row, "Sell 1", () =>
                {
                    if (!_session.TrySell(stack.ItemId, 1, out string error)) _session.Toast(error);
                    RebuildInventory();
                }, Orange, 24);
                UiFactory.SetSize(button.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(130f, 56f), new Vector2(-12f, 0f));
            }
        }

        private void BuyPlot()
        {
            if (!_session.TryBuyPlot(out string error)) _session.Toast(error);
        }

        private RectTransform MakeRow(Transform parent, float height)
        {
            var row = UiFactory.Panel(parent, "Row", RowColor);
            var element = row.gameObject.AddComponent<LayoutElement>();
            element.preferredHeight = height;
            element.minHeight = height;
            element.flexibleWidth = 1f;
            return row;
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }

        public void ShowToast(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            _toastText.text = message;
            _toastPanel.SetActive(true);
            _toastPanel.transform.SetAsLastSibling();
            _toastUntil = Time.unscaledTime + 2.8f;
        }

        private void Update()
        {
            if (_toastPanel != null && _toastPanel.activeSelf && Time.unscaledTime > _toastUntil)
            {
                _toastPanel.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_session != null) _session.Message -= ShowToast;
        }
    }
}
