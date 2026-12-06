using System.IO;
using GameJamITB.Coffee;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameJamITB.EditorTools
{
    /// <summary>
    /// Menu: GameJamITB > Create Coffee Shop Scene
    /// Dapur kopi 3D gaya Overcooked / Cooking Fever: kamera miring dari atas,
    /// barista (model boneka) di belakang meja, mesin-mesin bisa diklik.
    /// </summary>
    public static class CoffeeShopSceneBuilder
    {
        private const string Root = "Assets/_Project";
        private const string Models = Root + "/Art/Models/Coffee/";
        private const string ScenePath = Root + "/Scenes/Levels/CoffeeShop.unity";
        private const float MachineScale = 3f; // alat ukuran asli ~25 cm, diperbesar biar kebaca (chunky ala Overcooked)

        [MenuItem("GameJamITB/Create Coffee Shop Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Kamera miring dari depan-atas
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 40f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.98f, 0.9f, 0.78f);
            camGo.transform.position = new Vector3(0f, 6.2f, -6.5f);
            camGo.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            camGo.AddComponent<AudioListener>();

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.shadows = LightShadows.None; // bayangan sempat bikin render ungu/crash, nyalakan lagi nanti kalau aman
            sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.5f, 0.48f);

            // Ruangan
            var mFloor = Mat("Floor", new Color(0.82f, 0.68f, 0.5f));
            var mWall = Mat("Wall", new Color(0.55f, 0.78f, 0.75f));
            var mCounter = Mat("Counter", new Color(0.45f, 0.3f, 0.2f));
            var mTop = Mat("CounterTop", new Color(0.93f, 0.92f, 0.88f));
            var mServe = Mat("ServeMat", new Color(0.95f, 0.75f, 0.3f));

            Box("Floor", new Vector3(0, -0.05f, 0), new Vector3(12, 0.1f, 8), mFloor, false);
            Box("Back Wall", new Vector3(0, 1.5f, 2.6f), new Vector3(12, 3f, 0.2f), mWall, false);
            Box("Side Wall L", new Vector3(-6f, 1.5f, 0), new Vector3(0.2f, 3f, 8), mWall, false);
            Box("Side Wall R", new Vector3(6f, 1.5f, 0), new Vector3(0.2f, 3f, 8), mWall, false);

            // Meja belakang (tempat mesin) & meja depan (tempat saji)
            Box("Back Counter", new Vector3(0, 0.45f, 1.6f), new Vector3(9f, 0.9f, 1f), mCounter, false);
            Box("Back Counter Top", new Vector3(0, 0.92f, 1.6f), new Vector3(9.1f, 0.05f, 1.05f), mTop, false);
            Box("Front Counter", new Vector3(0, 0.45f, -2.4f), new Vector3(9f, 0.9f, 0.8f), mCounter, false);
            Box("Front Counter Top", new Vector3(0, 0.92f, -2.4f), new Vector3(9.1f, 0.05f, 0.85f), mTop, false);

            const float topY = 0.95f;
            // Alur: Grinder -> Tamper -> Espresso -> (Ketel) -> Serve ; Knock Box = buang
            Station("Grinder", "Coffee_CoffeeGrinder", new Vector3(-3.2f, topY, 1.6f),
                StationKind.Process, CoffeeItem.None, CoffeeItem.GroundPortafilter, 2f, Vector3.back);
            Station("Tamper", "Coffee_PortafilterAndTamper", new Vector3(-1.6f, topY, 1.6f),
                StationKind.Process, CoffeeItem.GroundPortafilter, CoffeeItem.TampedPortafilter, 1f, Vector3.back);
            Station("Mesin Espresso", "Coffee_EspressoMachine", new Vector3(0.2f, topY, 1.6f),
                StationKind.Process, CoffeeItem.TampedPortafilter, CoffeeItem.Espresso, 3f, Vector3.back);
            Station("Ketel Air Panas", "Coffee_GooseneckKettle", new Vector3(2f, topY, 1.6f),
                StationKind.Process, CoffeeItem.Espresso, CoffeeItem.Americano, 1.5f, Vector3.back);
            Station("Knock Box (buang)", "Coffee_Portafilter", new Vector3(3.6f, topY, 1.6f),
                StationKind.Trash, CoffeeItem.None, CoffeeItem.None, 0f, Vector3.back);

            // Titik saji di meja depan
            var serve = Box("Serve", new Vector3(0, topY + 0.03f, -2.4f), new Vector3(1.6f, 0.06f, 0.6f), mServe, true);
            AddStation(serve, "Serve (sajikan)", StationKind.Serve, CoffeeItem.None, CoffeeItem.None, 0f,
                serve.transform, Vector3.forward * 0.9f);

            // Barista
            var barista = CreateBarista();
            barista.transform.position = new Vector3(0, 0, -0.4f);

            new GameObject("Order Manager").AddComponent<CoffeeOrderManager>();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[GameJamITB] Scene kafe dibuat: " + ScenePath);
        }

        // ---------- Barista ----------

        private static GameObject CreateBarista()
        {
            var root = new GameObject("Barista");
            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(UnderwaterSceneBuilder.PlayerModelPath);
            if (model != null)
            {
                var m = (GameObject)PrefabUtility.InstantiatePrefab(model);
                m.transform.SetParent(body, false);
                foreach (var c in m.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                UnderwaterSceneBuilder.FitToSize(m, 1.7f);
                // taruh kaki di lantai
                var b = Bounds(m);
                m.transform.position += Vector3.up * (root.transform.position.y - b.min.y);
            }
            else
            {
                var cap = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Object.DestroyImmediate(cap.GetComponent<Collider>());
                cap.transform.SetParent(body, false);
                cap.transform.localPosition = Vector3.up;
            }

            var hold = new GameObject("HoldPoint").transform;
            hold.SetParent(body, false);
            hold.localPosition = new Vector3(0f, 1.05f, 0.35f);

            var carry = root.AddComponent<BaristaCarry>();
            var cso = new SerializedObject(carry);
            cso.FindProperty("holdPoint").objectReferenceValue = hold;
            cso.ApplyModifiedPropertiesWithoutUndo();

            var ctrl = root.AddComponent<BaristaController>();
            var bso = new SerializedObject(ctrl);
            bso.FindProperty("bodyVisual").objectReferenceValue = body;
            bso.FindProperty("boundsZ").vector2Value = new Vector2(-1.6f, 0.8f);
            bso.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        // ---------- Station ----------

        private static void Station(string name, string modelFile, Vector3 pos, StationKind kind,
            CoffeeItem requires, CoffeeItem produces, float duration, Vector3 facing)
        {
            var root = new GameObject(name);
            root.transform.position = pos;
            var visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Models + modelFile + ".fbx");
            if (model != null)
            {
                var m = (GameObject)PrefabUtility.InstantiatePrefab(model);
                m.transform.SetParent(visual, false);
                m.transform.localScale *= MachineScale;
                // pusatkan di X/Z dan duduk di atas meja
                var b = Bounds(m);
                m.transform.position += new Vector3(pos.x - b.center.x, pos.y - b.min.y, pos.z - b.center.z);
            }
            else
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(cube.GetComponent<Collider>());
                cube.transform.SetParent(visual, false);
                cube.transform.localPosition = Vector3.up * 0.4f;
                cube.transform.localScale = Vector3.one * 0.7f;
            }

            AddStation(root, name, kind, requires, produces, duration, visual, facing * 0.9f);
        }

        private static void AddStation(GameObject go, string name, StationKind kind, CoffeeItem requires,
            CoffeeItem produces, float duration, Transform visual, Vector3 standOffset)
        {
            // Collider klik mengikuti ukuran model
            if (go.GetComponent<Collider>() == null)
            {
                var col = go.AddComponent<BoxCollider>();
                var b = Bounds(go);
                col.center = go.transform.InverseTransformPoint(b.center);
                col.size = new Vector3(Mathf.Max(b.size.x, 0.6f), Mathf.Max(b.size.y, 0.4f), Mathf.Max(b.size.z, 0.6f));
            }

            var stand = new GameObject("InteractPoint").transform;
            stand.SetParent(go.transform, false);
            stand.position = new Vector3(go.transform.position.x, 0f, go.transform.position.z) + standOffset;

            var st = go.AddComponent<CoffeeStation>();
            var so = new SerializedObject(st);
            so.FindProperty("displayName").stringValue = name;
            so.FindProperty("kind").enumValueIndex = (int)kind;
            so.FindProperty("requires").enumValueIndex = (int)requires;
            so.FindProperty("produces").enumValueIndex = (int)produces;
            so.FindProperty("duration").floatValue = duration;
            so.FindProperty("interactPoint").objectReferenceValue = stand;
            so.FindProperty("visual").objectReferenceValue = visual;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Helper ----------

        private static Bounds Bounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.one * 0.5f);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        private static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool keepCollider)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static Material Mat(string name, Color color)
        {
            string dir = Root + "/Art/Materials/CoffeeShop";
            Directory.CreateDirectory(dir);
            string path = $"{dir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
