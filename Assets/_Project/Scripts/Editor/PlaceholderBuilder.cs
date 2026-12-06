using System.IO;
using GameJamITB.Combat;
using GameJamITB.Enemies;
using GameJamITB.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GameJamITB.EditorTools
{
    /// <summary>
    /// Menu: GameJamITB > Create Placeholders
    /// Membuat sprite kotak, prefab Player / Bullet / Enemy, dan scene PlaceholderTest.
    /// </summary>
    public static class PlaceholderBuilder
    {
        private const string SpritePath = "Assets/_Project/Art/Sprites/Square.png";
        private const string PrefabDir = "Assets/_Project/Prefabs";
        private const string ScenePath = "Assets/_Project/Scenes/Test/PlaceholderTest.unity";

        [MenuItem("GameJamITB/Create Placeholders")]
        public static void Build()
        {
            Sprite square = CreateSquareSprite();

            GameObject bulletPrefab = CreateBullet(square);
            GameObject enemyPrefab = CreateEnemy(square);
            GameObject playerPrefab = CreatePlayer(square, bulletPrefab);

            CreateScene(playerPrefab, enemyPrefab);
            Debug.Log("[GameJamITB] Placeholder dibuat. Scene: " + ScenePath);
        }

        private static Sprite CreateSquareSprite()
        {
            if (!File.Exists(SpritePath))
            {
                var tex = new Texture2D(16, 16);
                var px = new Color[16 * 16];
                for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                tex.SetPixels(px);
                File.WriteAllBytes(SpritePath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(SpritePath);
            }

            var imp = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 16; // 1 kotak = 1 unit
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        }

        private static GameObject CreateBullet(Sprite sq)
        {
            var go = new GameObject("Bullet");
            go.transform.localScale = new Vector3(0.25f, 0.12f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sq; sr.color = new Color(1f, 0.9f, 0.2f); sr.sortingOrder = 5;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            go.AddComponent<BoxCollider2D>().isTrigger = true;
            go.AddComponent<Bullet>();
            return SavePrefab(go, "Bullet");
        }

        private static GameObject CreateEnemy(Sprite sq)
        {
            var go = new GameObject("Enemy");
            go.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sq; sr.color = new Color(0.9f, 0.25f, 0.25f);
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<Enemy>();
            return SavePrefab(go, "Enemies/Enemy");
        }

        private static GameObject CreatePlayer(Sprite sq, GameObject bulletPrefab)
        {
            var go = new GameObject("Player");
            go.tag = "Player";
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sq; sr.color = new Color(0.3f, 0.6f, 1f); sr.sortingOrder = 1;
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<PlayerMovement>();

            var pivot = new GameObject("WeaponPivot").transform;
            pivot.SetParent(go.transform, false);

            var gun = new GameObject("Gun");
            gun.transform.SetParent(pivot, false);
            gun.transform.localPosition = new Vector3(0.55f, 0f, 0f);
            gun.transform.localScale = new Vector3(0.6f, 0.2f, 1f);
            var gsr = gun.AddComponent<SpriteRenderer>();
            gsr.sprite = sq; gsr.color = new Color(0.2f, 0.2f, 0.25f); gsr.sortingOrder = 2;

            var fire = new GameObject("FirePoint").transform;
            fire.SetParent(pivot, false);
            fire.localPosition = new Vector3(0.9f, 0f, 0f);

            var shooter = go.AddComponent<PlayerShooter>();
            var so = new SerializedObject(shooter);
            so.FindProperty("weaponPivot").objectReferenceValue = pivot;
            so.FindProperty("firePoint").objectReferenceValue = fire;
            so.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab;
            so.FindProperty("characterSprite").objectReferenceValue = null; // kotak tidak perlu di-flip
            so.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(go, "Characters/Player");
        }

        private static GameObject SavePrefab(GameObject go, string name)
        {
            string path = $"{PrefabDir}/{name}.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static void CreateScene(GameObject player, GameObject enemy)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.15f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            PrefabUtility.InstantiatePrefab(player);

            Vector2[] spots = { new(6, 3), new(-6, 3), new(6, -3), new(-6, -3), new(0, 5) };
            foreach (var p in spots)
            {
                var e = (GameObject)PrefabUtility.InstantiatePrefab(enemy);
                e.transform.position = p;
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
        }
    }
}
