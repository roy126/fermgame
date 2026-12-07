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

            var fenceColor = UiFactory.ParseColor("#8A5A36", Color.gray);
            for (int x = -12; x <= 12; x += 2)
            {
                PrimitiveFactory.Cube(transform, "Fence", new Vector3(x, 0.35f, -9.2f), new Vector3(0.12f, 0.7f, 0.12f), fenceColor, false);
            }
            for (int z = -9; z <= 9; z += 2)
            {
                PrimitiveFactory.Cube(transform, "Fence", new Vector3(-12.2f, 0.35f, z), new Vector3(0.12f, 0.7f, 0.12f), fenceColor, false);
            }
        }

        private void BuildDecor()
        {
            var trunk = UiFactory.ParseColor("#7A4E2D", Color.gray);
            var leaves = UiFactory.ParseColor("#4F8A4F", Color.green);

            CreateTree(new Vector3(-10.5f, 0f, 6.5f), trunk, leaves);
            CreateTree(new Vector3(11.5f, 0f, 7f), trunk, leaves);
            CreateTree(new Vector3(-10.5f, 0f, -7.5f), trunk, leaves);
            CreateTree(new Vector3(11.5f, 0f, -7.5f), trunk, leaves);
            CreateTree(new Vector3(5.5f, 0f, 7.5f), trunk, leaves);

            var rock = UiFactory.ParseColor("#8C8C8C", Color.gray);
            PrimitiveFactory.Sphere(transform, "Rock", new Vector3(-4.5f, 0.2f, 8f), new Vector3(0.8f, 0.5f, 0.7f), rock, false);
            PrimitiveFactory.Sphere(transform, "Rock", new Vector3(9.5f, 0.15f, -7f), new Vector3(0.6f, 0.35f, 0.5f), rock, false);
        }

        private void CreateTree(Vector3 position, Color trunk, Color leaves)
        {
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
            var crop = PrimitiveFactory.Sphere(root.transform, "Crop", new Vector3(0f, 0.2f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Color.green, false);
            var label = PrimitiveFactory.Label(root.transform, "", new Vector3(0f, 1.15f, 0f), 0.045f, Color.white);

            var view = new PlotView
            {
                Index = plot.Index,
                Root = root,
                Soil = soil,
                Crop = crop,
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
            root.transform.localPosition = new Vector3(-2.5f + index * 4.2f, 0f, -5.2f);

            var bodyColor = UiFactory.ParseColor(def.ColorHex, Color.white);
            var body = PrimitiveFactory.Cube(root.transform, "Body", new Vector3(0f, 1f, 0f), new Vector3(2.2f, 2f, 2.2f), bodyColor, true);
            PrimitiveFactory.Cube(root.transform, "Roof", new Vector3(0f, 2.25f, 0f), new Vector3(2.5f, 0.5f, 2.5f), UiFactory.ParseColor("#8A3F2F", Color.red), false);
            PrimitiveFactory.Cube(root.transform, "Door", new Vector3(0f, 0.65f, -1.13f), new Vector3(0.7f, 1.3f, 0.08f), UiFactory.ParseColor("#5A3A22", Color.black), false);
            var label = PrimitiveFactory.Label(root.transform, def.Name, new Vector3(0f, 3.1f, 0f), 0.06f, Color.white);

            var view = new BuildingView
            {
                Id = state.Id,
                Def = def,
                Root = root,
                Label = label
            };

            var interactable = body.AddComponent<Interactable>();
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

            if (def.Id == AnimalIds.Chicken)
            {
                PrimitiveFactory.Sphere(root.transform, "Body", new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.45f, 0.5f), bodyColor, true);
                PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.8f, -0.2f), new Vector3(0.28f, 0.28f, 0.28f), bodyColor, false);
                PrimitiveFactory.Cube(root.transform, "Beak", new Vector3(0f, 0.78f, -0.45f), new Vector3(0.12f, 0.08f, 0.18f), UiFactory.ParseColor("#E8A33D", Color.yellow), false);
                PrimitiveFactory.Cube(root.transform, "Comb", new Vector3(0f, 0.98f, -0.2f), new Vector3(0.12f, 0.12f, 0.18f), UiFactory.ParseColor("#C94B4B", Color.red), false);
            }
            else if (def.Id == AnimalIds.Cow)
            {
                var body = PrimitiveFactory.Capsule(root.transform, "Body", new Vector3(0f, 0.75f, 0f), new Vector3(0.65f, 0.8f, 0.65f), bodyColor, true);
                body.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.85f, -1f), new Vector3(0.45f, 0.45f, 0.45f), bodyColor, false);
                PrimitiveFactory.Cube(root.transform, "Spot", new Vector3(0.2f, 1.15f, 0f), new Vector3(0.5f, 0.25f, 0.5f), UiFactory.ParseColor("#3B3B3B", Color.black), false);
            }
            else
            {
                PrimitiveFactory.Sphere(root.transform, "Body", new Vector3(0f, 0.6f, 0f), new Vector3(0.75f, 0.55f, 0.7f), bodyColor, true);
                PrimitiveFactory.Sphere(root.transform, "Head", new Vector3(0f, 0.75f, -0.7f), new Vector3(0.4f, 0.4f, 0.4f), bodyColor, false);
                PrimitiveFactory.Cube(root.transform, "Snout", new Vector3(0f, 0.68f, -1f), new Vector3(0.25f, 0.2f, 0.2f), UiFactory.ParseColor("#D98A94", Color.magenta), false);
            }

            var label = PrimitiveFactory.Label(root.transform, def.Name, new Vector3(0f, 2.05f, 0f), 0.045f, Color.white);

            var view = new AnimalView
            {
                Id = state.Id,
                Def = def,
                Root = root,
                Label = label
            };

            var bodyObject = root.GetComponentsInChildren<Collider>().FirstOrDefault();
            if (bodyObject != null)
            {
                var interactable = bodyObject.gameObject.AddComponent<Interactable>();
                interactable.Tap = () => OnAnimalTapped(view);
            }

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
            public GameObject Crop;
            public TextMesh Label;

            public void Refresh(GameSession session)
            {
                var plot = session.Data.Plots[Index];
                if (plot.IsEmpty)
                {
                    Crop.SetActive(false);
                    PrimitiveFactory.SetColor(Soil, UiFactory.ParseColor("#6B4A2F", Color.gray));
                    Label.text = "";
                    return;
                }

                Crop.SetActive(true);
                var def = GameCatalog.Crops[plot.CropId];
                float progress = session.PlotProgress(plot);
                float size = Mathf.Lerp(0.18f, 0.75f, progress);
                Crop.transform.localScale = new Vector3(size, size, size);
                Crop.transform.localPosition = new Vector3(0f, 0.15f + size * 0.45f, 0f);
                PrimitiveFactory.SetColor(Crop, UiFactory.ParseColor(def.ColorHex, Color.green));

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
