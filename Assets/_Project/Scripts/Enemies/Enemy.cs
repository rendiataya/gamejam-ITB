using System.Collections;
using UnityEngine;

namespace GameJamITB.Enemies
{
    /// <summary>Musuh sederhana: punya HP, berkedip saat kena, mengejar player (opsional).</summary>
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private bool chasePlayer = true;

        private int health;
        private SpriteRenderer sr;
        private Color baseColor;
        private Transform player;

        private void Awake()
        {
            health = maxHealth;
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) baseColor = sr.color;
        }

        private void Start()
        {
            TryFindPlayer();
        }

        private void Update()
        {
            if (!chasePlayer) return;
            if (player == null) TryFindPlayer(); // player mungkin di-spawn setelah enemy
            if (player == null) return;
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }

        private void TryFindPlayer()
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        public void TakeDamage(int amount)
        {
            health -= amount;
            if (health <= 0) { Destroy(gameObject); return; }
            if (sr != null) { StopAllCoroutines(); StartCoroutine(Flash()); }
        }

        private IEnumerator Flash()
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            sr.color = baseColor;
        }
    }
}
