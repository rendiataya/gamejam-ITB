using UnityEngine;
using UnityEngine.InputSystem;

namespace GameJamITB.Player
{
    /// <summary>
    /// Membidik ke arah cursor dan menembak dengan klik kiri.
    /// Pasang di Player. FirePoint = child kosong di ujung senjata.
    /// </summary>
    public class PlayerShooter : MonoBehaviour
    {
        [Header("Referensi")]
        [SerializeField] private Transform weaponPivot;   // diputar ke arah cursor (opsional, default = transform ini)
        [SerializeField] private Transform firePoint;     // titik keluar peluru
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private SpriteRenderer characterSprite; // untuk flip kiri/kanan (opsional)
        [SerializeField] private Transform characterModel;       // model 3D, diputar menghadap kiri/kanan (opsional)
        [SerializeField] private float modelYawOffset = 0f;      // koreksi arah hadap bawaan model

        [Header("Tembakan")]
        [SerializeField] private float bulletSpeed = 15f;
        [SerializeField] private float fireRate = 0.8f;   // tembakan per detik (harpoon: pelan)
        [SerializeField] private bool holdToFire = false; // harpoon: satu klik = satu tembakan

        private Camera cam;
        private float nextFireTime;
        private Vector2 aimDirection = Vector2.right;

        private void Awake()
        {
            cam = Camera.main;
            if (weaponPivot == null) weaponPivot = transform;
            if (firePoint == null) firePoint = weaponPivot;
        }

        private void Update()
        {
            Aim();

            bool pressed = Mouse.current != null && (holdToFire ? Mouse.current.leftButton.isPressed : Mouse.current.leftButton.wasPressedThisFrame);
            if (pressed && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + 1f / fireRate;
                Shoot();
            }
        }

        private void Aim()
        {
            if (Mouse.current == null) return;
            Vector3 mouse = Mouse.current.position.ReadValue();
            mouse.z = Mathf.Abs(cam.transform.position.z - weaponPivot.position.z);
            Vector2 mouseWorld = cam.ScreenToWorldPoint(mouse);

            Vector2 dir = mouseWorld - (Vector2)weaponPivot.position;
            if (dir.sqrMagnitude < 0.0001f) return;
            aimDirection = dir.normalized;

            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            bool facingLeft = aimDirection.x < 0f;

            if (weaponPivot != transform)
            {
                weaponPivot.rotation = Quaternion.Euler(0f, 0f, angle);
                // balik senjata supaya tidak terbalik saat bidik ke kiri
                Vector3 s = weaponPivot.localScale;
                s.y = Mathf.Abs(s.y) * (facingLeft ? -1f : 1f);
                weaponPivot.localScale = s;
            }

            if (characterSprite != null) characterSprite.flipX = facingLeft;
            if (characterModel != null)
                characterModel.localRotation = Quaternion.Euler(0f, (facingLeft ? -90f : 90f) + modelYawOffset, 0f);
        }

        private void Shoot()
        {
            if (bulletPrefab == null) return;

            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            GameObject b = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));

            if (b.TryGetComponent(out Combat.Bullet bullet))
                bullet.Launch(aimDirection * bulletSpeed, gameObject);
            else if (b.TryGetComponent(out Rigidbody2D rb))
                rb.linearVelocity = aimDirection * bulletSpeed;
        }
    }
}
