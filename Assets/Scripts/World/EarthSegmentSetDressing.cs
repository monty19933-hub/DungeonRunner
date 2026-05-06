using System.Collections.Generic;
using UnityEngine;

namespace DungeonRunner.World
{
    [RequireComponent(typeof(EarthSegment))]
    public sealed class EarthSegmentSetDressing : MonoBehaviour
    {
        private const string RootName = "__SetDressing";

        private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();

        private EarthSegment segment;

        private void Start()
        {
            segment = GetComponent<EarthSegment>();
            if (transform.Find(RootName) != null)
            {
                return;
            }

            var root = new GameObject(RootName).transform;
            root.SetParent(transform);
            root.localPosition = Vector3.zero;
            root.localRotation = Quaternion.identity;
            root.localScale = Vector3.one;

            BuildSharedShoulders(root);

            switch (segment.Biome)
            {
                case EarthBiome.CityNight:
                    BuildCity(root);
                    break;
                case EarthBiome.OceanUnderwater:
                    BuildOcean(root);
                    break;
                case EarthBiome.Rainforest:
                    BuildRainforest(root);
                    break;
                case EarthBiome.ArcticStation:
                    BuildArctic(root);
                    break;
                case EarthBiome.DesertHighway:
                    BuildDesert(root);
                    break;
                case EarthBiome.CoastalStorm:
                case EarthBiome.FarmlandDawn:
                default:
                    BuildSimpleLandmarks(root);
                    break;
            }
        }

        private void BuildSharedShoulders(Transform root)
        {
            CreateCube(root, "Left Shoulder", new Vector3(-6.2f, -0.08f, segment.Length * 0.5f), new Vector3(3.4f, 0.08f, segment.Length), MaterialFor("Shoulder_Dark", new Color(0.09f, 0.1f, 0.11f)));
            CreateCube(root, "Right Shoulder", new Vector3(6.2f, -0.08f, segment.Length * 0.5f), new Vector3(3.4f, 0.08f, segment.Length), MaterialFor("Shoulder_Dark", new Color(0.09f, 0.1f, 0.11f)));
        }

        private void BuildCity(Transform root)
        {
            var glass = MaterialFor("City_Glass", new Color(0.08f, 0.12f, 0.18f));
            var window = MaterialFor("City_WindowGlow", new Color(1f, 0.82f, 0.36f));
            var road = MaterialFor("City_SideRoad", new Color(0.015f, 0.017f, 0.019f));

            CreateCube(root, "Left Side Road", new Vector3(-5.6f, 0.01f, segment.Length * 0.5f), new Vector3(1.2f, 0.04f, segment.Length), road);
            CreateCube(root, "Right Side Road", new Vector3(5.6f, 0.01f, segment.Length * 0.5f), new Vector3(1.2f, 0.04f, segment.Length), road);

            for (var i = 0; i < 6; i++)
            {
                var z = 2f + i * 4f;
                CreateSkyscraper(root, new Vector3(-9.4f, 0f, z), 5f + (i % 3) * 2.5f, glass, window);
                CreateSkyscraper(root, new Vector3(9.4f, 0f, z + 1.7f), 6f + ((i + 1) % 4) * 2f, glass, window);
            }

            for (var i = 0; i < 4; i++)
            {
                CreateCar(root, new Vector3(-5.6f, 0.28f, i * 6f), 7f + i, new Color(0.9f, 0.08f, 0.05f));
                CreateCar(root, new Vector3(5.6f, 0.28f, i * 6f + 2f), -6f - i, new Color(0.08f, 0.24f, 0.9f));
            }
        }

        private void BuildOcean(Transform root)
        {
            var water = MaterialFor("Ocean_WaterVolume", new Color(0.02f, 0.28f, 0.38f, 0.48f));
            var sand = MaterialFor("Ocean_Sand", new Color(0.58f, 0.5f, 0.34f));
            var kelp = MaterialFor("Ocean_Kelp", new Color(0.08f, 0.42f, 0.18f));
            var coral = MaterialFor("Ocean_Coral", new Color(0.95f, 0.36f, 0.25f));

            CreateCube(root, "Underwater Tint Volume", new Vector3(0f, 2.6f, segment.Length * 0.5f), new Vector3(18f, 5f, segment.Length), water);
            CreateCube(root, "Sea Floor Left", new Vector3(-8f, -0.02f, segment.Length * 0.5f), new Vector3(5.5f, 0.08f, segment.Length), sand);
            CreateCube(root, "Sea Floor Right", new Vector3(8f, -0.02f, segment.Length * 0.5f), new Vector3(5.5f, 0.08f, segment.Length), sand);

            for (var i = 0; i < 8; i++)
            {
                CreateKelp(root, new Vector3(-6f - i % 3, 0.7f, 2f + i * 2.6f), kelp, 1.2f + (i % 4) * 0.35f);
                CreateKelp(root, new Vector3(6f + i % 3, 0.7f, 3f + i * 2.4f), kelp, 1.1f + (i % 3) * 0.4f);
            }

            for (var i = 0; i < 5; i++)
            {
                CreateFish(root, new Vector3(-7.2f, 1.8f + i * 0.25f, 2f + i * 4f), 2.6f + i * 0.5f);
                CreateFish(root, new Vector3(7.2f, 2.1f + i * 0.2f, 3f + i * 3.7f), -2.4f - i * 0.4f);
            }

            for (var i = 0; i < 6; i++)
            {
                CreateStarfish(root, new Vector3((i % 2 == 0 ? -7f : 7f), 0.05f, 2.5f + i * 3.4f), coral);
            }
        }

        private void BuildRainforest(Transform root)
        {
            var trunk = MaterialFor("Rainforest_Trunk", new Color(0.28f, 0.16f, 0.08f));
            var leaf = MaterialFor("Rainforest_Leaves", new Color(0.04f, 0.35f, 0.12f));

            for (var i = 0; i < 12; i++)
            {
                var side = i % 2 == 0 ? -1f : 1f;
                CreateTree(root, new Vector3(side * (6.1f + i % 4), 0f, 1.5f + i * 1.8f), trunk, leaf, 2.4f + (i % 3) * 0.5f);
            }
        }

        private void BuildArctic(Transform root)
        {
            var ice = MaterialFor("Arctic_Ice", new Color(0.72f, 0.9f, 0.96f));
            var metal = MaterialFor("Arctic_Metal", new Color(0.55f, 0.58f, 0.62f));

            for (var i = 0; i < 6; i++)
            {
                CreateCube(root, "Ice Ridge", new Vector3(i % 2 == 0 ? -7.4f : 7.4f, 0.25f, 2f + i * 3.5f), new Vector3(2.5f, 0.5f, 1.2f), ice);
                CreateCube(root, "Research Crate", new Vector3(i % 2 == 0 ? -5.6f : 5.6f, 0.35f, 4f + i * 3.2f), new Vector3(0.9f, 0.7f, 0.9f), metal);
            }
        }

        private void BuildDesert(Transform root)
        {
            var sand = MaterialFor("Desert_Sand", new Color(0.72f, 0.58f, 0.32f));
            var dish = MaterialFor("Desert_Dish", new Color(0.78f, 0.8f, 0.76f));

            for (var i = 0; i < 5; i++)
            {
                CreateCube(root, "Dune", new Vector3(i % 2 == 0 ? -8f : 8f, 0.2f, 2f + i * 4f), new Vector3(4f, 0.4f, 2f), sand);
                CreateSatelliteDish(root, new Vector3(i % 2 == 0 ? -6.2f : 6.2f, 0.9f, 4f + i * 4f), dish);
            }
        }

        private void BuildSimpleLandmarks(Transform root)
        {
            var material = MaterialFor("Landmark_Generic", new Color(0.35f, 0.35f, 0.32f));
            for (var i = 0; i < 6; i++)
            {
                CreateCube(root, "Landmark", new Vector3(i % 2 == 0 ? -7f : 7f, 0.5f, 2f + i * 3f), new Vector3(1.5f, 1f, 1.5f), material);
            }
        }

        private static void CreateSkyscraper(Transform root, Vector3 position, float height, Material glass, Material window)
        {
            CreateCube(root, "Skyscraper", position + Vector3.up * (height * 0.5f), new Vector3(2.3f, height, 2.3f), glass);
            for (var y = 1; y < height - 1f; y += 1.1f)
            {
                CreateCube(root, "Window Strip", position + new Vector3(0f, y, -1.18f), new Vector3(1.65f, 0.08f, 0.04f), window);
            }
        }

        private static void CreateCar(Transform root, Vector3 position, float speed, Color color)
        {
            var car = new GameObject("Moving Car").transform;
            car.SetParent(root);
            car.localPosition = position;
            car.localRotation = speed >= 0f ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);

            var body = CreateCube(car, "Body", Vector3.zero, new Vector3(0.9f, 0.35f, 1.6f), MaterialFor($"Car_{color}", color));
            body.transform.localPosition = Vector3.zero;
            CreateCube(car, "Cabin", new Vector3(0f, 0.28f, -0.1f), new Vector3(0.65f, 0.28f, 0.75f), MaterialFor("Car_Glass", new Color(0.35f, 0.75f, 0.9f)));

            var mover = car.gameObject.AddComponent<LoopingLocalMover>();
            mover.Configure(Vector3.forward, speed, -2f, 26f);
        }

        private static void CreateKelp(Transform root, Vector3 position, Material material, float height)
        {
            var kelp = CreateCylinder(root, "Seaweed", position + Vector3.up * (height * 0.5f), 0.08f, height, material);
            kelp.AddComponent<SwayAnimator>();
        }

        private static void CreateFish(Transform root, Vector3 position, float speed)
        {
            var fish = new GameObject("Swimming Fish").transform;
            fish.SetParent(root);
            fish.localPosition = position;
            fish.localRotation = speed >= 0f ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.Euler(0f, -90f, 0f);

            var bodyMaterial = MaterialFor("Fish_SilverBlue", new Color(0.55f, 0.75f, 0.88f));
            CreateCapsule(fish, "Body", Vector3.zero, new Vector3(0.35f, 0.22f, 0.75f), bodyMaterial);
            CreateCube(fish, "Tail", new Vector3(0f, 0f, -0.45f), new Vector3(0.08f, 0.32f, 0.32f), bodyMaterial);

            var mover = fish.gameObject.AddComponent<LoopingLocalMover>();
            mover.Configure(Vector3.forward, speed, -2f, 26f, 0.12f, 2.4f);
        }

        private static void CreateStarfish(Transform root, Vector3 position, Material material)
        {
            var star = new GameObject("Starfish").transform;
            star.SetParent(root);
            star.localPosition = position;
            star.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            for (var i = 0; i < 5; i++)
            {
                var arm = CreateCube(star, "Arm", Vector3.zero, new Vector3(0.12f, 0.05f, 0.65f), material);
                arm.transform.localRotation = Quaternion.Euler(0f, i * 72f, 0f);
                arm.transform.localPosition = arm.transform.forward * 0.25f;
            }
        }

        private static void CreateTree(Transform root, Vector3 position, Material trunk, Material leaf, float height)
        {
            CreateCylinder(root, "Tree Trunk", position + Vector3.up * (height * 0.5f), 0.14f, height, trunk);
            var canopy = CreatePrimitive(root, PrimitiveType.Sphere, "Canopy", position + Vector3.up * (height + 0.65f), new Vector3(1.5f, 1.2f, 1.5f), leaf);
            canopy.AddComponent<SwayAnimator>();
        }

        private static void CreateSatelliteDish(Transform root, Vector3 position, Material material)
        {
            CreateCylinder(root, "Dish Pole", position + Vector3.down * 0.35f, 0.06f, 0.8f, material);
            var dish = CreatePrimitive(root, PrimitiveType.Sphere, "Satellite Dish", position + Vector3.up * 0.25f, new Vector3(0.9f, 0.18f, 0.9f), material);
            dish.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
        }

        private static GameObject CreateCube(Transform root, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            return CreatePrimitive(root, PrimitiveType.Cube, name, localPosition, localScale, material);
        }

        private static GameObject CreateCylinder(Transform root, string name, Vector3 localPosition, float radius, float height, Material material)
        {
            return CreatePrimitive(root, PrimitiveType.Cylinder, name, localPosition, new Vector3(radius, height * 0.5f, radius), material);
        }

        private static GameObject CreateCapsule(Transform root, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            return CreatePrimitive(root, PrimitiveType.Capsule, name, localPosition, localScale, material);
        }

        private static GameObject CreatePrimitive(Transform root, PrimitiveType type, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(root);
            obj.transform.localPosition = localPosition;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = localScale;
            obj.GetComponent<Renderer>().sharedMaterial = material;

            var collider = obj.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }

            return obj;
        }

        private static Material MaterialFor(string name, Color color)
        {
            if (Materials.TryGetValue(name, out var existing))
            {
                return existing;
            }

            var material = new Material(Shader.Find("Standard"))
            {
                name = name,
                color = color
            };

            if (color.a < 1f)
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
            }

            Materials[name] = material;
            return material;
        }
    }
}
