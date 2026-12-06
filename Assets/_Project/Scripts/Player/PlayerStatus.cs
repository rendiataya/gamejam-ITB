using System.Collections;
using UnityEngine;

namespace GameJamITB.Player
{
    /// <summary>Status efek pada player (mis. lumpuh karena ubur-ubur).</summary>
    public class PlayerStatus : MonoBehaviour
    {
        [SerializeField] private Color paralyzedTint = new Color(0.6f, 1f, 1f);

        private PlayerMovement movement;
        private PlayerShooter shooter;
        private Rigidbody2D rb;
        private SpriteRenderer sr;
        private Color baseColor;
        private Coroutine routine;

        public bool IsParalyzed { get; private set; }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            shooter = GetComponent<PlayerShooter>();
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) baseColor = sr.color;
        }

        public void Paralyze(float duration)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(ParalyzeRoutine(duration));
        }

        private IEnumerator ParalyzeRoutine(float duration)
        {
            IsParalyzed = true;
            if (movement) movement.enabled = false;
            if (shooter) shooter.enabled = false;
            if (rb) rb.linearVelocity = Vector2.zero;

            float t = 0f;
            while (t < duration)
            {
                if (sr) sr.color = (Mathf.FloorToInt(t * 12f) % 2 == 0) ? paralyzedTint : baseColor;
                t += Time.deltaTime;
                yield return null;
            }

            if (sr) sr.color = baseColor;
            if (movement) movement.enabled = true;
            if (shooter) shooter.enabled = true;
            IsParalyzed = false;
            routine = null;
        }
    }
}
