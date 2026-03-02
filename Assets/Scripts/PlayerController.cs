using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CubePuzzle
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerController : MonoBehaviour
    {
        private const float GroundNormalThreshold = 0.5f;

        [Header("Movement")]
        [SerializeField] private float maxSpeed = 6f;
        [SerializeField] private float groundAccel = 80f;
        [SerializeField] private float airAccel = 45f;
        [SerializeField] private float groundDecel = 90f;

        [Header("Jump")]
        [SerializeField] private float jumpVelocity = 12f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBuffer = 0.10f;
        [SerializeField] private float jumpCutMultiplier = 0.5f; // release early -> shorter jump

        [Header("Grounding")]
        [SerializeField] private LayerMask groundMask = ~0; // set in inspector (recommended)

        [Header("Input")]
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;

        private Rigidbody2D rb;

        private readonly HashSet<int> groundColliders = new();
        private float lastGroundedTime = -999f;
        private float lastJumpPressedTime = -999f;
        private bool jumpHeld;

        private bool IsGrounded => groundColliders.Count > 0;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            jumpAction.action.Enable();

            jumpAction.action.performed += OnJumpPressed;
            jumpAction.action.canceled  += OnJumpReleased;
        }

        private void OnDisable()
        {
            jumpAction.action.performed -= OnJumpPressed;
            jumpAction.action.canceled  -= OnJumpReleased;
        }

        private void FixedUpdate()
        {
            // Keep the grounded timestamp current while touching ground.
            if (IsGrounded)
                lastGroundedTime = Time.time;

            // --- Horizontal movement (acceleration / deceleration) ---
            float inputX     = moveAction.action.ReadValue<Vector2>().x;
            float targetSpeed = inputX * maxSpeed;
            float accel      = IsGrounded ? groundAccel : airAccel;
            float speedDiff  = targetSpeed - rb.linearVelocity.x;

            if (IsGrounded && Mathf.Abs(inputX) < 0.01f)
            {
                // Decelerate to a stop when no input is held on the ground.
                float decelAmount = Mathf.Min(Mathf.Abs(rb.linearVelocity.x), groundDecel * Time.fixedDeltaTime);
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x - Mathf.Sign(rb.linearVelocity.x) * decelAmount,
                    rb.linearVelocity.y);
            }
            else
            {
                float change = Mathf.Clamp(speedDiff, -accel * Time.fixedDeltaTime, accel * Time.fixedDeltaTime);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x + change, rb.linearVelocity.y);
            }

            // --- Buffered jump + coyote time ---
            bool buffered  = (Time.time - lastJumpPressedTime) <= jumpBuffer;
            bool canCoyote = (Time.time - lastGroundedTime)    <= coyoteTime;

            if (buffered && (IsGrounded || canCoyote))
                DoJump();

            // --- Variable jump height: cut upward velocity when jump is released early ---
            if (!jumpHeld && rb.linearVelocity.y > 0f)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }

        private void OnJumpPressed(InputAction.CallbackContext _)
        {
            lastJumpPressedTime = Time.time;
            jumpHeld = true;
        }

        private void OnJumpReleased(InputAction.CallbackContext _)
        {
            jumpHeld = false;
        }

        private void DoJump()
        {
            lastJumpPressedTime = -999f; // consume the buffer
            lastGroundedTime    = -999f; // consume coyote time
            rb.linearVelocity   = new Vector2(rb.linearVelocity.x, jumpVelocity);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Layer filter: ignore colliders not in the configured ground mask.
            if (((1 << collision.collider.gameObject.layer) & groundMask) == 0)
                return;

            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > GroundNormalThreshold)
                {
                    groundColliders.Add(collision.collider.GetInstanceID());
                    break;
                }
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            // Remove unconditionally — exit contacts may have lateral normals (ledge walk-off),
            // so we cannot rely on a normal check here to identify ground contacts.
            groundColliders.Remove(collision.collider.GetInstanceID());
        }

        /// <summary>
        /// Call from CubeManager before disabling/rotating faces.
        /// When clearVelocity is true (default), also zeroes linear and angular velocity.
        /// </summary>
        public void ResetGroundState(bool clearVelocity = true)
        {
            groundColliders.Clear();
            lastGroundedTime    = -999f;
            lastJumpPressedTime = -999f;
            jumpHeld            = false;

            if (clearVelocity)
            {
                rb.linearVelocity  = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }
}