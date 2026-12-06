using UnityEngine;

namespace GameJamITB.Coffee
{
    public enum StationKind { Process, Trash, Serve }

    /// <summary>
    /// Mesin/alat yang bisa diklik. Process: terima item 'requires', kerjakan 'duration' detik,
    /// lalu hasil 'produces' siap diambil (klik lagi). Trash: buang barang. Serve: sajikan ke pelanggan.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CoffeeStation : MonoBehaviour
    {
        [SerializeField] private string displayName = "Station";
        [SerializeField] private StationKind kind = StationKind.Process;
        [SerializeField] private CoffeeItem requires = CoffeeItem.None;
        [SerializeField] private CoffeeItem produces = CoffeeItem.None;
        [SerializeField] private float duration = 2f;
        [SerializeField] private Transform interactPoint; // tempat barista berdiri
        [SerializeField] private Transform visual;        // untuk efek hover / goyang saat bekerja

        private enum State { Idle, Working, Ready }
        private State state = State.Idle;
        private float timer;
        private bool hovered;
        private Vector3 visualBaseScale = Vector3.one;
        private string feedback;
        private float feedbackUntil;

        public string DisplayName => displayName;
        public Vector3 InteractPosition => interactPoint != null ? interactPoint.position : transform.position;

        private void Awake()
        {
            if (visual == null) visual = transform;
            visualBaseScale = visual.localScale;
        }

        private void Update()
        {
            if (state == State.Working)
            {
                timer += Time.deltaTime;
                if (timer >= duration) state = State.Ready;
            }

            float s = 1f;
            if (hovered) s = 1.06f;
            if (state == State.Working) s += Mathf.Sin(Time.time * 30f) * 0.015f;
            if (state == State.Ready) s += Mathf.Abs(Mathf.Sin(Time.time * 4f)) * 0.04f;
            visual.localScale = visualBaseScale * s;
        }

        public void SetHover(bool value) => hovered = value;

        /// <summary>Dipanggil barista saat sudah sampai di station.</summary>
        public void Interact(BaristaCarry carry)
        {
            switch (kind)
            {
                case StationKind.Trash:
                    if (carry.Item == CoffeeItem.None) { Say("Tangan kosong"); return; }
                    carry.Clear();
                    Say("Dibuang");
                    return;

                case StationKind.Serve:
                    if (!CoffeeItemInfo.IsDrink(carry.Item)) { Say("Bawa minuman dulu"); return; }
                    var orders = Object.FindFirstObjectByType<CoffeeOrderManager>();
                    if (orders != null && orders.TryServe(carry.Item)) { carry.Clear(); Say("Disajikan!"); }
                    else Say("Tidak ada yang pesan " + CoffeeItemInfo.Label(carry.Item));
                    return;
            }

            if (state == State.Working) { Say("Tunggu..."); return; }

            if (state == State.Ready)
            {
                if (carry.Item != CoffeeItem.None) { Say("Tangan penuh"); return; }
                carry.Set(produces);
                state = State.Idle;
                return;
            }

            if (carry.Item != requires)
            {
                Say(requires == CoffeeItem.None ? "Kosongkan tangan dulu" : "Butuh: " + CoffeeItemInfo.Label(requires));
                return;
            }

            carry.Clear();
            timer = 0f;
            state = State.Working;
        }

        private void Say(string msg)
        {
            feedback = msg;
            feedbackUntil = Time.time + 1.5f;
        }

        private void OnGUI()
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * 0.9f);
            if (sp.z < 0f) return;
            float x = sp.x, y = Screen.height - sp.y;

            if (hovered)
                GUI.Label(new Rect(x - 80, y - 46, 160, 20), displayName, CenteredLabel());

            if (state == State.Working)
            {
                float p = Mathf.Clamp01(timer / duration);
                GUI.Box(new Rect(x - 40, y - 24, 80, 12), GUIContent.none);
                var old = GUI.color; GUI.color = new Color(0.3f, 0.9f, 0.4f);
                GUI.DrawTexture(new Rect(x - 38, y - 22, 76 * p, 8), Texture2D.whiteTexture);
                GUI.color = old;
            }
            else if (state == State.Ready)
            {
                GUI.Label(new Rect(x - 80, y - 28, 160, 20), "Siap: " + CoffeeItemInfo.Label(produces), CenteredLabel());
            }

            if (Time.time < feedbackUntil)
                GUI.Label(new Rect(x - 100, y - 66, 200, 20), feedback, CenteredLabel());
        }

        private static GUIStyle centered;
        private static GUIStyle CenteredLabel()
        {
            if (centered == null)
            {
                centered = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                centered.normal.textColor = Color.white;
            }
            return centered;
        }
    }
}
