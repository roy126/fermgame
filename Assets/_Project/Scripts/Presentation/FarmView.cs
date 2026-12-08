using System;
using System.Collections.Generic;
using System.Linq;
using FermGame.Core;
using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class FarmView : MonoBehaviour
    {
        private GameSession _session;
        private Transform _dynamicRoot;
        private GameObject _tutorialPointer;
        private readonly List<PlotView> _plots = new List<PlotView>();
        private readonly Dictionary<string, AnimalView> _animals = new Dictionary<string, AnimalView>();
        private readonly Dictionary<string, BuildingView> _buildings = new Dictionary<string, BuildingView>();

        public string SelectedCrop { get; set; } = CropIds.Wheat;
        public Action<string> BuildingSelected;
        public Action OrdersSelected;

        public void Build(GameSession session)
        {
            _session = session;
            transform.position = Vector3.zero;

            BuildGround();
            BuildDecor();
            BuildOrderBoard();
            BuildTutorialPointer();

            _dynamicRoot = new GameObject("Dynamic").transform;
            _dynamicRoot.SetParent(transform, false);
            RebuildDynamic();
        }

        public void Refresh()
        {
            if (_session == null) return;
            if (NeedsRebuild()) RebuildDynamic();

            foreach (var plot in _plots) plot.Refresh(_session);
            foreach (var animal in _animals.Values) animal.Refresh(_session);
            foreach (var building in _buildings.Values) building.Refresh(_session);
        }

        public void UpdateTutorialPointer(int step)
        {
            if (_tutorialPointer == null) return;
            if (!TryGetTutorialTarget(step, out var position))
            {
                _tutorialPointer.SetActive(false);
                return;
            }

            _tutorialPointer.SetActive(true);
            float bob = Mathf.Sin(Time.time * 3.2f) * 0.16f;
            _tutorialPointer.transform.position = position + Vector3.up * (0.35f + bob);
            _tutorialPointer.transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
        }

        private bool TryGetTutorialTarget(int step, out Vector3 position)
        {
            position = Vector3.zero;
            if ((step == 0 || step == 1) && _plots.Count > 0)
            {
                position = _plots[0].Root.transform.position + Vector3.up * 1.45f;
                return true;
            }

            if (step == 4 || step == 5)
            {
                var chicken = _animals.Values.FirstOrDefault(a => a.Def.Id == AnimalIds.Chicken);
                if (chicken != null)
                {
                    position = chicken.Root.transform.position + Vector3.up * 1.45f;
                    return true;
                }
            }

            return false;
        }

        private void BuildTutorialPointer()
        {
            _tutorialPointer = PrimitiveFactory.Cube(transform, "TutorialPointer", new Vector3(0f, -5f, 0f), new Vector3(0.32f, 0.32f, 0.32f), UiFactory.ParseColor("#FFE066", Color.yellow), false);
            _tutorialPointer.transform.rotation = Quaternion.Euler(0f, 45f, 45f);
            _tutorialPointer.SetActive(false);
        }

        private bool NeedsRebuild()
        {
            return _plots.Count != _session.Data.Plots.Count
                   || _animals.Count != _session.Data.Animals.Count
                   || _buildings.Count != _session.Data.Buildings.Count;
        }

        private void RebuildDynamic()
        {
            if (_dynamicRoot != null) Destroy(_dynamicRoot.gameObject);
            _dynamicRoot = new GameObject("Dynamic").transform;
            _dynamicRoot.SetParent(transform, false);

            _plots.Clear();
            _animals.Clear();
            _buildings.Clear();

            for (int i = 0; i < _session.Data.Plots.Count; i++)
            {
                _plots.Add(CreatePlot(_session.Data.Plots[i]));
            }

            foreach (var building in _session.Data.Buildings)
            {
                if (!GameCatalog.Buildings.TryGetValue(building.TypeId, out var def)) continue;
                _buildings[building.Id] = CreateBuilding(building, def);
            }

            foreach (var animal in _session.Data.Animals)
            {
                if (!GameCatalog.Animals.TryGetValue(animal.TypeId, out var def)) continue;
                _animals[animal.Id] = CreateAnimal(animal, def);
            }
        }

        private void BuildGround()
        {
            var grass = UiFactory.ParseColor("#7FB069", Color.green);
            PrimitiveFactory.Cube(transform, "Ground", new Vector3(0f, -0.15f, 0f), new Vector3(28f, 0.3f, 20f), grass, false);

            var path = UiFactory.ParseColor("#C9A66B", Color.yellow);
            PrimitiveFactory.Cube(transform, "Path", new Vector3(0f, -0.01f, -3.2f), new Vector3(28f, 0.05f, 1.4f), path, false);
            PrimitiveFactory.Cube(transform, "Path2", new Vector3(8.5f, -0.01f, 0f), new Vector3(1.4f, 0.05f, 20f), path, false);

            for (int x = -10; x <= 10; x += 3)
            {
                if (ArtLibrary.Spawn("Art/Props/fence", transform, new Vector3(x, 0f, -9.2f), 0f) == null)
                {
                    PrimitiveFactory.Cube(transform, "Fence", new Vector3(x, 0.35f, -9.2f), new Vector3(0.12f, 0.7f, 0.12f), UiFactory.ParseColor("#8A5A36", Color.gray), false);
                }
            }
            for (int z = -9; z <= 9; z += 3)
            {
                if (ArtLibrary.Spawn("Art/Props/fence", transform, new Vector3(-12.2f, 0f, z), 90f) == null)
                {
                    PrimitiveFactory.Cube(transform, "Fence", new Vector3(-12.2f, 0.35f, z), new Vector3(0.12f, 0.7f, 0.12f), UiFactory.ParseColor("#8A5A36", Color.gray), false);
                }
            }
        }

        private void BuildDecor()
        {
            CreateTree(new Vector3(-10.5f, 0f, 6.5f));
            CreateTree(new Vector3(11.5f, 0f, 7f));
            CreateTree(new Vector3(-10.5f, 0f, -7.5f));
            CreateTree(new Vector3(11.5f, 0f, -7.5f));
            CreateTree(new Vector3(5.5f, 0f, 7.5f));

            if (ArtLibrary.Spawn("Art/Props/rock", transform, new Vector3(-4.5f, 0f, 8f), 35f, 0.9f) == null)
            {
                PrimitiveFactory.Sphere(transform, "Rock", new Vector3(-4.5f, 0.2f, 8f), new Vector3(0.8f, 0.5f, 0.7f), UiFactory.ParseColor("#8C8C8C", Color.gray), false);
            }
            if (ArtLibrary.Spawn("Art/Props/rock", transform, new Vector3(9.5f, 0f, -7f), 120f, 0.65f) == null)
            {
                PrimitiveFactory.Sphere(transform, "Rock", new Vector3(9.5f, 0.15f, -7f), new Vector3(0.6f, 0.35f, 0.5f), UiFactory.ParseColor("#8C8C8C", Color.gray), false);
            }

            ArtLibrary.Spawn("Art/Props/crate", transform, new Vector3(-4.6f, 0f, -7.4f), 15f);
            ArtLibrary.Spawn("Art/Props/barrel", transform, new Vector3(-3.6f, 0f, -7.4f), 0f);
            ArtLibrary.Spawn("Art/Props/well", transform, new Vector3(12.2f, 0f, 2.0f), 0f);
            ArtLibrary.Spawn("Art/Props/haybale", transform, new Vector3(6.5f, 0f, 6.0f), 20f);

            var farmhouse = ArtLibrary.Spawn("Art/Buildings/farmhouse", transform, new Vector3(-10.8f, 0f, 4.5f), 0f, 0.8f);
            var barn = ArtLibrary.Spawn("Art/Buildings/barn", transform, new Vector3(11.3f, 0f, -1.5f), 0f, 0.8f);
            if (farmhouse == null) Debug.LogWarning("Farmhouse art missing.");
            if (barn == null) Debug.LogWarning("Barn art missing.");
        }

        private static Bounds CalculateBounds(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(Vector3.zero, Vector3.zero);

            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        private void CreateTree(Vector3 position)
        {
            float yaw = position.x * 17f + position.z * 7f;
            if (ArtLibrary.Spawn("Art/Props/tree", transform, position, yaw, 0.9f) != null) return;

            var trunk = UiFactory.ParseColor("#7A4E2D", Color.gray);
            var leaves = UiFactory.ParseColor("#4F8A4F", Color.green);
            PrimitiveFactory.Cylinder(transform, "TreeTrunk", position + new Vector3(0f, 0.9f, 0f), new Vector3(0.35f, 0.9f, 0.35f), trunk, false);
            PrimitiveFactory.Sphere(transform, "TreeLeaves", position + new Vector3(0f, 2.2f, 0f), new Vector3(1.8f, 1.6f, 1.8f), leaves, false);
            PrimitiveFactory.Sphere(transform, "TreeLeaves", position + new Vector3(0.7f, 1.8f, 0.2f), new Vector3(1.2f, 1.1f, 1.2f), leaves, false);
        }

        private void BuildOrderBoard()
        {
            var root = new GameObject("OrderBoard");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(8.5f, 0f, 4.5f);

            var wood = UiFactory.ParseColor("#8A5A36", Color.gray);
            PrimitiveFactory.Cube(root.transform, "Post", new Vector3(-0.7f, 1f, 0f), new Vector3(0.18f, 2f, 0.18f), wood, false);
            PrimitiveFactory.Cube(root.transform, "Post", new Vector3(0.7f, 1f, 0f), new Vector3(0.18f, 2f, 0.18f), wood, false);
            var board = PrimitiveFactory.Cube(root.transform, "Board", new Vector3(0f, 1.7f, 0f), new Vector3(1.9f, 1.1f, 0.16f), UiFactory.ParseColor("#D9B47A", Color.yellow), true);
            PrimitiveFactory.Label(root.transform, "ORDERS", new Vector3(0f, 2.35f, 0f), 0.06f, Color.white);

            var interactable = board.AddComponent<Interactable>();
            interactable.Tap = () => OrdersSelected?.Invoke();
        }

        private PlotView CreatePlot(PlotState plot)
        {
            var root = new GameObject("Plot_" + plot.Index);
            root.transform.SetParent(_dynamicRoot, false);

            int col = plot.Index % 3;
            int row = plot.Index / 3;
            root.transform.localPosition = new Vector3(-7.5f + col * 1.25f, 0f, -1.8f + row * 1.25f);

            var soil = PrimitiveFactory.Cube(root.transform, "Soil", new Vector3(0f, 0.05f, 0f), new Vector3(1.05f, 0.12f, 1.05f), UiFactory.ParseColor("#6B4A2F", Color.gray), true);
            var cropRoot = new GameObject("CropVisual");
            cropRoot.transform.SetParent(root.transform, false);
            cropRoot.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            var fallback = PrimitiveFactory.Sphere(cropRoot.transform, "FallbackCrop", new Vector3(0f, 0.1f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Color.green, false);
            fallback.SetActive(false);
            var label = PrimitiveFactory.Label(root.transform, "", new Vector3(0f, 1.35f, 0f), 0.045f, Color.white);

            var view = new PlotView
            {
                Index = plot.Index,
                Root = root,
                Soil = soil,
                CropRoot = cropRoot,
                Fallback = fallback,
                Label = label
            };

            var interactable = soil.AddComponent<Interactable>();
            interactable.Tap = () => OnPlotTapped(view);
            return view;
        }

        private void OnPlotTapped(PlotView view)
        {
            var plot = _session.Data.Plots[view.Index];
            if (plot.IsEmpty)
            {
                if (!_session.TryPlant(view.Index, SelectedCrop, out string error)) _session.Toast(error);
                return;
            }

            if (_session.IsPlotReady(plot))
            {
                if (!_session.TryHarvest(view.Index, out string error)) _session.Toast(error);
            }
            else
            {
                _session.Toast("Ready in " + GameSession.FormatDuration(plot.ReadyAtMs - _session.NowMs));
            }
        }

        private BuildingView CreateBuilding(BuildingState state, BuildingDef def)
        {
            var root = new GameObject("Building_" + def.Id);
            root.transform.SetParent(_dynamicRoot, false);

            int index = Mathf.Max(0, GameCatalog.BuildingList.FindIndex(b => b.Id == def.Id));
            root.transform.localPosition = new Vector3(-3.6f + index * 4.6f, 0f, -5.2f);

            var model = ArtLibrary.Spawn($"Art/Buildings/{def.Id}", root.transform, Vector3.zero, 0f, 0.85f);
            if (model == null)
            {
                var bodyColor = UiFactory.ParseColor(def.ColorHex, Color.white);
                PrimitiveFactory.Cube(root.transform, "Body", new Vector3(0f, 1f, 0f), new Vector3(2.2f, 2f, 2.2f), bodyColor, false);
                PrimitiveFactory.Cube(root.transform, "Roof", new Vector3(0f, 2.25f, 0f), new Vector3(2.5f, 0.5f, 2.5f), UiFactory.ParseColor("#8A3F2F", Color.red), false);
                PrimitiveFactory.Cube(root.transform, "Door", new Vector3(0f, 0.65f, -1.13f), new Vector3(0.7f, 1.3f, 0.08f), UiFactory.ParseColor("#5A3A22", Color.black), false);
            }

            float labelY = 3.9f;
            if (model != null) labelY = CalculateBounds(model).max.y + 0.35f;
            var label = PrimitiveFactory.Label(root.transform, def.Name, new Vector3(0f, labelY, 0f), 0.06f, Color.white);

            var view = new BuildingView
            {
                Id = state.Id,
                Def = def,
                Root = root,
                Label = label
            };

            var hitbox = root.AddComponent<BoxCollider>();
            hitbox.center = new Vector3(0f, 1.6f, 0f);
            hitbox.size = new Vector3(3.6f, 3.2f, 3.4f);

            var interactable = root.AddComponent<Interactable>();
            interactable.Tap = () => BuildingSelected?.Invoke(state.Id);
            return view;
        }

        private AnimalView CreateAnimal(AnimalState state, AnimalDef def)
        {
            var root = new GameObject("Animal_" + state.Id);
            root.transform.SetParent(_dynamicRoot, false);

            var sameType = _session.Data.Animals.Where(a => a.TypeId == def.Id).ToList();
            int slot = Mathf.Max(0, sameType.FindIndex(a => a.Id == state.Id));
            int typeIndex = Mathf.Max(0, GameCatalog.AnimalList.FindIndex(a => a.Id == def.Id));
            root.transform.localPosition = new Vector3(-6.5f + typeIndex * 4.5f + slot * 1.1f, 0f, 5.2f);

            var pen = PrimitiveFactory.Cube(root.transform, "Pen", new Vector3(0f, 0.05f, 0f), new Vector3(3.4f, 0.12f, 3.4f), UiFactory.ParseColor("#9BBF6A", Color.green), false);
            var bodyColor = UiFactory.ParseColor(def.ColorHex, Color.white);

            var model = ArtLibrary.Spawn($"Art/Animals/{def.Id}", root.transform, Vector3.zero, slot * 25f);
            if (model == null)
            {

                if (def.Id == AnimalIds.Chicken)
                {
                    PrimitiveFactory.Sphere(root.transform, "Body", new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.45f, 0.5f), bodyColor, false);
                    PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.8f, -0.2f), new Vector3(0.28f, 0.28f, 0.28f), bodyColor, false);
                    PrimitiveFactory.Cube(root.transform, "Beak", new Vector3(0f, 0.78f, -0.45f), new Vector3(0.12f, 0.08f, 0.18f), UiFactory.ParseColor("#E8A33D", Color.yellow), false);
                    PrimitiveFactory.Cube(root.transform, "Comb", new Vector3(0f, 0.98f, -0.2f), new Vector3(0.12f, 0.12f, 0.18f), UiFactory.ParseColor("#C94B4B", Color.red), false);
                }
                else if (def.Id == AnimalIds.Cow)
                {
                    var body = PrimitiveFactory.Capsule(root.transform, "Body", new Vector3(0f, 0.75f, 0f), new Vector3(0.65f, 0.8f, 0.65f), bodyColor, false);
                    body.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.85f, -1f), new Vector3(0.45f, 0.45f, 0.45f), bodyColor, false);
                    PrimitiveFactory.Cube(root.transform, "Spot", new Vector3(0.2f, 1.15f, 0f), new Vector3(0.5f, 0.25f, 0.5f), UiFactory.ParseColor("#3B3B3B", Color.black), false);
                }
                else
                {
                    PrimitiveFactory.Sphere(root.transform, "Body", new Vector3(0f, 0.6f, 0f), new Vector3(0.75f, 0.55f, 0.7f), bodyColor, false);
                    PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.75f, -0.7f), new Vector3(0.4f, 0.4f, 0.4f), bodyColor, false);
                    PrimitiveFactory.Cube(root.transform, "Snout", new Vector3(0f, 0.68f, -1f), new Vector3(0.25f, 0.2f, 0.2f), UiFactory.ParseColor("#D98A94", Color.magenta), false);
                }
            }

            if (model != null) model.AddComponent<IdleMotion>().Configure(0.02f, 1.4f, slot * 1.3f);
            if (model != null) model.AddComponent<AnimalMotion>().Configure(def.Id);

            float labelY = def.Id == AnimalIds.Chicken ? 1.45f : def.Id == AnimalIds.Cow ? 2.05f : 1.75f;
            if (model != null) labelY = CalculateBounds(model).max.y + 0.25f;
            var label = PrimitiveFactory.Label(root.transform, def.Name, new Vector3(0f, labelY, 0f), 0.045f, Color.white);

            var view = new AnimalView
            {
                Id = state.Id,
                Def = def,
                Root = root,
                Label = label
            };

            var hitbox = root.AddComponent<BoxCollider>();
            hitbox.center = new Vector3(0f, def.Id == AnimalIds.Chicken ? 0.45f : 0.65f, 0f);
            hitbox.size = def.Id == AnimalIds.Chicken
                ? new Vector3(1.1f, 1.0f, 1.1f)
                : new Vector3(1.6f, 1.3f, 2.2f);

            var interactable = root.AddComponent<Interactable>();
            interactable.Tap = () => OnAnimalTapped(view);

            return view;
        }

        private void OnAnimalTapped(AnimalView view)
        {
            var animal = _session.Data.Animals.FirstOrDefault(a => a.Id == view.Id);
            if (animal == null) return;

            if (!animal.HasProduct)
            {
                if (!_session.TryFeedAnimal(view.Id, out string error)) _session.Toast(error);
                return;
            }

            if (_session.IsAnimalReady(animal))
            {
                if (!_session.TryCollectAnimal(view.Id, out string error)) _session.Toast(error);
            }
            else
            {
                _session.Toast("Ready in " + GameSession.FormatDuration(animal.ReadyAtMs - _session.NowMs));
            }
        }

        private sealed class PlotView
        {
            public int Index;
            public GameObject Root;
            public GameObject Soil;
            public GameObject CropRoot;
            public GameObject Fallback;
            public TextMesh Label;
            private int _artStage = -1;

            public void Refresh(GameSession session)
            {
                var plot = session.Data.Plots[Index];
                if (plot.IsEmpty)
                {
                    CropRoot.SetActive(false);
                    _artStage = -1;
                    Label.text = "";
                    return;
                }

                CropRoot.SetActive(true);
                var def = GameCatalog.Crops[plot.CropId];
                float progress = session.PlotProgress(plot);
                int stage = progress < 0.34f ? 0 : progress < 0.67f ? 1 : 2;

                if (stage != _artStage)
                {
                    _artStage = stage;
                    foreach (Transform child in CropRoot.transform)
                    {
                        if (child.gameObject != Fallback) UnityEngine.Object.Destroy(child.gameObject);
                    }

                    var model = ArtLibrary.Spawn($"Art/Crops/{plot.CropId}_stage{stage}", CropRoot.transform, Vector3.zero, Index * 37f, 1.25f);
                    if (model != null)
                    {
                        Fallback.SetActive(false);
                        model.AddComponent<IdleMotion>().Configure(0.008f, 1.1f, Index * 1.7f);
                        Label.transform.localPosition = new Vector3(0f, CalculateBounds(model).max.y + 0.25f, 0f);
                    }
                    else
                    {
                        Fallback.SetActive(true);
                        float size = Mathf.Lerp(0.18f, 0.75f, progress);
                        Fallback.transform.localScale = new Vector3(size, size, size);
                        Fallback.transform.localPosition = new Vector3(0f, size * 0.45f, 0f);
                        PrimitiveFactory.SetColor(Fallback, UiFactory.ParseColor(def.ColorHex, Color.green));
                        Label.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                    }
                }

                if (Fallback.activeSelf)
                {
                    float size = Mathf.Lerp(0.18f, 0.75f, progress);
                    Fallback.transform.localScale = new Vector3(size, size, size);
                    Fallback.transform.localPosition = new Vector3(0f, size * 0.45f, 0f);
                }

                if (session.IsPlotReady(plot))
                {
                    Label.text = "Harvest!";
                    Label.color = UiFactory.ParseColor("#FFE066", Color.yellow);
                }
                else
                {
                    Label.text = GameSession.FormatDuration(plot.ReadyAtMs - session.NowMs);
                    Label.color = Color.white;
                }
            }
        }

        private sealed class AnimalView
        {
            public string Id;
            public AnimalDef Def;
            public GameObject Root;
            public TextMesh Label;

            public void Refresh(GameSession session)
            {
                var animal = session.Data.Animals.FirstOrDefault(a => a.Id == Id);
                if (animal == null) return;

                if (!animal.HasProduct)
                {
                    Label.text = Def.Name + "\nFeed " + Def.FeedCount + " " + GameCatalog.ItemName(Def.FeedItemId);
                    Label.color = Color.white;
                }
                else if (session.IsAnimalReady(animal))
                {
                    Label.text = Def.Name + "\nCollect " + GameCatalog.ItemName(Def.ProductItemId);
                    Label.color = UiFactory.ParseColor("#FFE066", Color.yellow);
                }
                else
                {
                    Label.text = Def.Name + "\n" + GameSession.FormatDuration(animal.ReadyAtMs - session.NowMs);
                    Label.color = Color.white;
                }
            }
        }

        private sealed class BuildingView
        {
            public string Id;
            public BuildingDef Def;
            public GameObject Root;
            public TextMesh Label;

            public void Refresh(GameSession session)
            {
                var building = session.Data.Buildings.FirstOrDefault(b => b.Id == Id);
                if (building == null) return;

                int ready = building.Jobs.Count(job => session.NowMs >= job.EndMs);
                if (ready > 0)
                {
                    Label.text = Def.Name + "\nCollect!";
                    Label.color = UiFactory.ParseColor("#FFE066", Color.yellow);
                }
                else if (building.Jobs.Count > 0)
                {
                    long soonest = building.Jobs.Min(job => job.EndMs);
                    Label.text = Def.Name + "\n" + GameSession.FormatDuration(soonest - session.NowMs);
                    Label.color = Color.white;
                }
                else
                {
                    Label.text = Def.Name + "\nTap to produce";
                    Label.color = Color.white;
                }
            }
        }
    }
}
