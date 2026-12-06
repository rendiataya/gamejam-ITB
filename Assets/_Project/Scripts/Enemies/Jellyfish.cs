using GameJamITB.Player;
using UnityEngine;

namespace GameJamITB.Enemies
{
    /// <summary>
    /// Ubur-ubur: melayang naik-turun dengan denyut, hanyut pelan ke samping,
    /// dan melumpuhkan player kalau tersentuh. HP diatur komponen Enemy.
    /// </summary>
    public class Jellyfish : MonoBehaviour
    {
        [Header("Gerak")]
        [SerializeField] private float bobHeight = 0.6f;
        [SerializeField] private float bobSpeed = 1.2f;
        [SerializeField] private float driftSpeed = 0.4f;
        [SerializeField] private float driftRange = 3f;
        [SerializeField] private Transform visual;          // model 3D / sprite, untuk efek denyut
        [SerializeField] private float pulseAmount = 0.12f;

        [Header("Sengatan")]
        [SerializeField] private float paralyzeDuration = 1.5f;
        [SerializeField] private float stingCooldown = 2.5f;

        private Vector3 origin;
        private Vector3 visualBaseScale = Vector3.one;
        private float phase;
        private float nextStingTime;

        private void Start()
        {
            origin = transform.position;
            phase = Random.value * 10f;
            if (visual != null) visualBaseScale = visual.localScale;
        }

        private void Update()
        {
            float t = Time.time * bobSpeed + phase;
            float x = Mathf.Sin(t * 0.3f) * driftRange * Mathf.Clamp01(driftSpeed);
            float y = Mathf.Sin(t) * bobHeight;
            transform.position = origin + new Vector3(x, y, 0f);

            if (visual != null)
            {
                // denyut: memipih saat naik, memanjang saat turun
                float p = Mathf.Sin(t * 2f) * pulseAmount;
                visual.localScale = Vector3.Scale(visualBaseScale, new Vector3(1f + p, 1f - p, 1f + p));
            }
        }

        private void OnTriggerEnter2D(Collider2D other) => TrySting(other);
        private void OnTriggerStay2D(Collider2D other) => TrySting(other);
        private void OnCollisionEnter2D(Collision2D c) => TrySting(c.collider);
        private void OnCollisionStay2D(Collision2D c) => TrySting(c.collider);

        private void TrySting(Collider2D other)
        {
            if (Time.time < nextStingTime) return;
            var status = other.GetComponentInParent<PlayerStatus>();
            if (status == null) return;
            status.Paralyze(paralyzeDuration);
            nextStingTime = Time.time + stingCooldown;
        }
    }
}
