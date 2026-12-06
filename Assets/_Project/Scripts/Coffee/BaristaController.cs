using UnityEngine;
using UnityEngine.InputSystem;

namespace GameJamITB.Coffee
{
    /// <summary>
    /// Klik mesin -> barista jalan ke mesin itu -> interaksi (gaya Cooking Fever / Overcooked).
    /// WASD juga bisa dipakai untuk jalan manual.
    /// </summary>
    [RequireComponent(typeof(BaristaCarry))]
    public class BaristaController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float turnSpeed = 720f;
        [SerializeField] private float arriveDistance = 0.15f;
        [SerializeField] private Vector2 boundsX = new Vector2(-4f, 4f);
        [SerializeField] private Vector2 boundsZ = new Vector2(-1.5f, 0.5f);
        [SerializeField] private Transform bodyVisual; // untuk efek bob saat jalan

        private BaristaCarry carry;
        private CoffeeStation target;
        private CoffeeStation hovered;
        private Camera cam;
        private Vector3 bodyBasePos;

        private void Awake()
        {
            carry = GetComponent<BaristaCarry>();
            cam = Camera.main;
            if (bodyVisual != null) bodyBasePos = bodyVisual.localPosition;
        }

        private void Update()
        {
            UpdateHover();

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && hovered != null)
                target = hovered;

            Vector3 move = ManualInput();
            if (move.sqrMagnitude > 0.01f) target = null; // WASD membatalkan klik

            if (target != null)
            {
                Vector3 goal = target.InteractPosition; goal.y = transform.position.y;
                Vector3 to = goal - transform.position;
                if (to.magnitude <= arriveDistance)
                {
                    FaceTowards(target.transform.position - transform.position);
                    target.Interact(carry);
                    target = null;
                }
                else move = to.normalized;
            }

            if (move.sqrMagnitude > 0.001f)
            {
                Vector3 p = transform.position + move * moveSpeed * Time.deltaTime;
                p.x = Mathf.Clamp(p.x, boundsX.x, boundsX.y);
                p.z = Mathf.Clamp(p.z, boundsZ.x, boundsZ.y);
                transform.position = p;
                FaceTowards(move);
            }

            if (bodyVisual != null)
            {
                float bob = move.sqrMagnitude > 0.001f ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.05f : 0f;
                bodyVisual.localPosition = bodyBasePos + Vector3.up * bob;
            }
        }

        private Vector3 ManualInput()
        {
            var kb = Keyboard.current;
            if (kb == null) return Vector3.zero;
            float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
            float z = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
            return new Vector3(x, 0, z).normalized;
        }

        private void FaceTowards(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            var rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
        }

        private void UpdateHover()
        {
            CoffeeStation found = null;
            var mouse = Mouse.current;
            if (mouse != null && cam != null)
            {
                Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
                if (Physics.Raycast(ray, out var hit, 100f))
                    found = hit.collider.GetComponentInParent<CoffeeStation>();
            }
            if (found != hovered)
            {
                if (hovered != null) hovered.SetHover(false);
                hovered = found;
                if (hovered != null) hovered.SetHover(true);
            }
        }
    }
}
