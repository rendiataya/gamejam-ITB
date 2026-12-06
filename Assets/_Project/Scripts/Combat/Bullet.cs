using UnityEngine;

namespace GameJamITB.Combat
{
    /// <summary>
    /// Peluru 2D. Butuh Rigidbody2D (Gravity Scale 0) + Collider2D (Is Trigger).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float lifetime = 2f;
        [SerializeField] private int damage = 1;

        private Rigidbody2D rb;
        private GameObject owner;
        private bool hasHit;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        public void Launch(Vector2 velocity, GameObject shooter)
        {
            owner = shooter;
            rb.linearVelocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;
            if (owner != null && other.transform.IsChildOf(owner.transform)) return;
            if (other.isTrigger) return; // abaikan trigger lain (peluru lain, zona, dll.)

            hasHit = true;
            other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}
