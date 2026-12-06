using System.Collections.Generic;
using UnityEngine;

namespace GameJamITB.Coffee
{
    /// <summary>Pesanan pelanggan: muncul berkala, punya batas waktu, skor bertambah saat disajikan.</summary>
    public class CoffeeOrderManager : MonoBehaviour
    {
        [SerializeField] private float spawnInterval = 10f;
        [SerializeField] private float orderTime = 45f;
        [SerializeField] private int maxOrders = 3;
        [SerializeField] private int rewardPerOrder = 10;

        private class Order { public CoffeeItem drink; public float timeLeft; }

        private readonly List<Order> orders = new();
        private float spawnTimer;
        private int score;
        private int missed;

        private void Start() => Spawn();

        private void Update()
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval && orders.Count < maxOrders) { spawnTimer = 0f; Spawn(); }

            for (int i = orders.Count - 1; i >= 0; i--)
            {
                orders[i].timeLeft -= Time.deltaTime;
                if (orders[i].timeLeft <= 0f) { orders.RemoveAt(i); missed++; }
            }
        }

        private void Spawn()
        {
            var drink = Random.value < 0.5f ? CoffeeItem.Espresso : CoffeeItem.Americano;
            orders.Add(new Order { drink = drink, timeLeft = orderTime });
        }

        public bool TryServe(CoffeeItem drink)
        {
            for (int i = 0; i < orders.Count; i++)
            {
                if (orders[i].drink != drink) continue;
                score += rewardPerOrder + Mathf.RoundToInt(orders[i].timeLeft / 5f);
                orders.RemoveAt(i);
                return true;
            }
            return false;
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(12, 12, 260, 300));
            GUILayout.Box($"Skor: {score}    Terlewat: {missed}");
            foreach (var o in orders)
            {
                GUILayout.BeginHorizontal("box");
                GUILayout.Label(CoffeeItemInfo.Label(o.drink), GUILayout.Width(120));
                GUILayout.Label(Mathf.CeilToInt(o.timeLeft) + " dtk");
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();

            GUI.Label(new Rect(12, Screen.height - 70, 600, 60),
                "Klik mesin untuk berinteraksi (atau WASD + klik).\n" +
                "Espresso: Grinder > Tamper > Mesin Espresso > Serve.   Americano: Espresso + Ketel.\n" +
                "Knock Box = buang barang.");
        }
    }
}
