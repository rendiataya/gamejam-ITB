using UnityEngine;

namespace GameJamITB.Coffee
{
    /// <summary>Barang yang sedang dibawa barista, ditampilkan sebagai gelas kecil di tangan.</summary>
    public class BaristaCarry : MonoBehaviour
    {
        [SerializeField] private Transform holdPoint;

        private GameObject heldVisual;
        public CoffeeItem Item { get; private set; } = CoffeeItem.None;

        public void Set(CoffeeItem item)
        {
            Item = item;
            RefreshVisual();
        }

        public void Clear() => Set(CoffeeItem.None);

        private void RefreshVisual()
        {
            if (heldVisual != null) Destroy(heldVisual);
            if (Item == CoffeeItem.None || holdPoint == null) return;

            heldVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(heldVisual.GetComponent<Collider>());
            heldVisual.transform.SetParent(holdPoint, false);
            heldVisual.transform.localScale = new Vector3(0.12f, 0.07f, 0.12f);
            var r = heldVisual.GetComponent<Renderer>();
            r.material.color = CoffeeItemInfo.Color(Item);
        }

        private void OnGUI()
        {
            if (Item == CoffeeItem.None) return;
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * 2f);
            if (sp.z < 0f) return;
            GUI.Box(new Rect(sp.x - 90, Screen.height - sp.y - 12, 180, 24), "Bawa: " + CoffeeItemInfo.Label(Item));
        }
    }
}
