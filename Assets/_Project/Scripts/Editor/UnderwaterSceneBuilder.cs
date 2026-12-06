using System.IO;
using GameJamITB.Enemies;
using GameJamITB.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameJamITB.EditorTools
{
    /// <summary>
    /// Menu: GameJamITB > Create Underwater Hunting Scene
    /// Scene berburu tampak samping di bawah laut + enemy ubur-ubur dari model jellyfish_paralyze.
    /// Jalankan "Create Placeholders" dulu (butuh prefab Player & Enemy).
    /// </summary>
    public static class UnderwaterSceneBuilder
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/Levels/UnderwaterHunt.unity";
        private const string ModelBase = Root + "/Art/Models/jellyfish_paralyze";
        private const string JellyPrefabPath = Root + "/Prefabs/Enemies/Jellyfish.prefab";

        [MenuItem("GameJamITB/Create Underwater Hunting Scene")]
        public static void Build()
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Characters/Player.prefab");
            var fish = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Enemy.prefab");
            if (player == null || fish == null)
            {
                PlaceholderBuilder.Build();
                player = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Characters/Player.prefab");
                fish = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Enemy.prefab");
            }

            EnsurePlayerStatus(player);
            var jelly = CreateJellyfishPrefab();
            var gradient = MakeTexture("WaterGradient", 4, 64, (x, y) =>
                Color.Lerp(new Color(0.02f, 0.08f, 0.18f), new Color(0.15f, 0.55f, 0.75f), y / 63f));
            var square = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Sprites/Square.png");

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Kamera samping
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.12f, 0.22f);
            camGo.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();

            // Cahaya untuk model 3D ubur-ubur
            var light = new GameObject("Sun (underwater)").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.6f, 0.85f, 1f);
            light.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientLight = new Color(0.2f, 0.35f, 0.45f);

            // Latar air (gradasi gelap di bawah, terang di atas)
            // Quad 3D opaque (bukan sprite) supaya tidak menimpa model 3D ubur-ubur.
            var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            bg.name = "Water Background";
            Object.DestroyImmediate(bg.GetComponent<Collider>());
            bg.transform.position = new Vector3(0, 0, 20);
            bg.transform.localScale = new Vector3(60f, 14.5f, 1f);
            bg.GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("WaterBackground", gradient.texture);

            // Permukaan & dasar laut
            MakeBlock("Sea Floor", square, new Vector3(0, -6.5f), new Vector2(60, 2f), new Color(0.35f, 0.3f, 0.2f), true, -10);
            MakeBlock("Surface", square, new Vector3(0, 7f), new Vector2(60, 1f), new Color(0.6f, 0.9f, 1f, 0.35f), true, -10);
            MakeBlock("Wall L", square, new Vector3(-14f, 0), new Vector2(1, 14), Color.clear, true, 0);
            MakeBlock("Wall R", square, new Vector3(14f, 0), new Vector2(1, 14), Color.clear, true, 0);

            // Rumput laut sederhana
            for (int i = 0; i < 14; i++)
            {
                float x = -13f + i * 2f + Random.Range(-0.5f, 0.5f);
                float h = Random.Range(1f, 2.8f);
                MakeBlock("Seaweed", square, new Vector3(x, -5.5f + h / 2f), new Vector2(0.25f, h),
                    new Color(0.1f, Random.Range(0.4f, 0.6f), 0.25f), false, -5);
            }

            MakeBubbles();

            // Player di tengah
            var p = (GameObject)PrefabUtility.InstantiatePrefab(player);
            p.transform.position = new Vector3(-8, 0, 0);
            AttachPlayerModel(p);

            // Ubur-ubur
            Vector2[] jellySpots = { new(0, 1), new(5, 4), new(9, -3) };
            foreach (var s in jellySpots)
            {
                var j = (GameObject)PrefabUtility.InstantiatePrefab(jelly);
                j.transform.position = s;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[GameJamITB] Scene bawah laut dibuat: " + ScenePath);
        }

        // ---------- Ubur-ubur ----------

        private static GameObject CreateJellyfishPrefab()
        {
            var root = new GameObject("Jellyfish");
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.6f;

            Transform visual;
            var model = FindModel();
            if (model != null)
            {
                var m = (GameObject)PrefabUtility.InstantiatePrefab(model);
                m.name = "Model";
                m.transform.SetParent(root.transform, false);
                foreach (var c in m.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                FitToSize(m, 1.4f);
                visual = m.transform;
            }
            else
            {
                Debug.LogWarning("[GameJamITB] Model jellyfish_paralyze belum bisa diimport (Blender belum terpasang / belum diexport ke FBX). Pakai placeholder.");
                var v = new GameObject("Visual (placeholder)");
                v.transform.SetParent(root.transform, false);
                v.transform.localScale = new Vector3(1.2f, 1f, 1f);
                var sr = v.AddComponent<SpriteRenderer>();
                sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Sprites/Square.png");
                sr.color = new Color(0.8f, 0.5f, 1f, 0.8f);
                visual = v.transform;
            }

            var enemy = root.AddComponent<Enemy>();
            var eso = new SerializedObject(enemy);
            eso.FindProperty("chasePlayer").boolValue = false;
            eso.FindProperty("maxHealth").intValue = 2;
            eso.ApplyModifiedPropertiesWithoutUndo();

            var jf = root.AddComponent<Jellyfish>();
            var jso = new SerializedObject(jf);
            jso.FindProperty("visual").objectReferenceValue = visual;
            jso.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(Path.GetDirectoryName(JellyPrefabPath));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, JellyPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject FindModel()
        {
            foreach (var ext in new[] { ".fbx", ".FBX", ".glb", ".obj", ".blend" })
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(ModelBase + ext);
                if (go != null) return go;
            }
            return null;
        }

        internal static void FitToSize(GameObject go, float size)
        {
            var rends = go.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return;
            var b = rends[0].bounds;
            foreach (var r in rends) b.Encapsulate(r.bounds);
            float max = Mathf.Max(b.size.x, b.size.y, b.size.z);
            if (max <= 0f) return;
            go.transform.localScale *= size / max;
            // pusatkan
            b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
            go.transform.position -= new Vector3(b.center.x - go.transform.parent.position.x, b.center.y - go.transform.parent.position.y, 0f);
        }

        // ---------- Player model ----------

        public const string PlayerModelPath = Root + "/Art/Models/Characters/PlayerDoll.fbx";

        /// <summary>Ganti kotak biru dengan model boneka (tampak samping).</summary>
        private static void AttachPlayerModel(GameObject player)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerModelPath);
            if (model == null) { Debug.LogWarning("[GameJamITB] PlayerDoll.fbx tidak ditemukan, player tetap kotak."); return; }

            var pivot = new GameObject("Model").transform;
            pivot.SetParent(player.transform, false);
            var m = (GameObject)PrefabUtility.InstantiatePrefab(model);
            m.transform.SetParent(pivot, false);
            foreach (var c in m.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            FitToSize(m, 1.3f);
            pivot.localRotation = Quaternion.Euler(0, 90, 0);

            var sr = player.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;

            var so = new SerializedObject(player.GetComponent<PlayerShooter>());
            so.FindProperty("characterModel").objectReferenceValue = pivot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Helper ----------

        private static void EnsurePlayerStatus(GameObject playerPrefab)
        {
            if (playerPrefab.GetComponent<PlayerStatus>() != null) return;
            var path = AssetDatabase.GetAssetPath(playerPrefab);
            var contents = PrefabUtility.LoadPrefabContents(path);
            contents.AddComponent<PlayerStatus>();
            PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
        }

        private static GameObject MakeBlock(string name, Sprite sq, Vector3 pos, Vector2 size, Color color, bool solid, int order)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sq; sr.color = color; sr.sortingOrder = order;
            if (solid) go.AddComponent<BoxCollider2D>();
            return go;
        }

        private static void MakeBubbles()
        {
            var go = new GameObject("Bubbles");
            go.transform.position = new Vector3(0, -6f, 0);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 6f;
            main.startSpeed = 1.2f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.18f);
            main.startColor = new Color(0.8f, 0.95f, 1f, 0.5f);
            main.maxParticles = 200;
            var em = ps.emission; em.rateOverTime = 12f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(26, 0.1f, 1);
            sh.rotation = new Vector3(-90, 0, 0);
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.3f; noise.frequency = 0.5f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sortingOrder = -4;
            r.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        }

        private static Material MakeUnlitMaterial(string name, Texture tex)
        {
            string path = $"{Root}/Art/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprite MakeTexture(string name, int w, int h, System.Func<int, int, Color> fn)
        {
            string path = $"{Root}/Art/Sprites/{name}.png";
            var tex = new Texture2D(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, fn(x, y));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 4; // 4x64 px -> 1x16 unit
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
