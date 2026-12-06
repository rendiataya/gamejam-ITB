using UnityEngine;
using UnityEngine.InputSystem;

namespace GameJamITB.Player
{
    /// <summary>Gerak top-down WASD / panah.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;

        private Rigidbody2D rb;
        private Vector2 input;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) { input = Vector2.zero; return; }
            float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
            input = new Vector2(x, y).normalized;
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = input * moveSpeed;
        }
    }
}
