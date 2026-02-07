using MiniGames.Core;
using UnityEngine;

namespace MiniGames.MG_DinoRun
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class PlayerRunner : MonoBehaviour
    {
        [Header("Jump")]
        public float jumpForce = 12f;
        public float gravityScale = 5f;
        [Tooltip("바닥에서 떨어진 뒤에도 점프가 되는 여유 시간")]
        public float coyoteTime = 0.15f;
        [Tooltip("버튼을 조금 먼저 눌러도 점프가 되는 버퍼 시간")]
        public float jumpBuffer = 0.12f;
        [Tooltip("점프 키를 일찍 떼면 낮게 뜨기")]
        public float lowJumpCut = 0.5f;

        [Header("Ground Check")]
        public Transform groundCheck;         
        public float groundRadius = 0.1f;
        public LayerMask groundMask;          

        [Header("Collision")]
        public LayerMask obstacleMask;        

        Rigidbody2D rb;
        float coyoteTimer;
        float bufferTimer;
        bool isGrounded, wasGrounded;
        Animator anim;

        void Awake()
        {
            anim = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = gravityScale;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }

        void Update()
        {
            if (DinoRunGameMode.I == null || DinoRunGameMode.I.State != GameState.Playing)
                return;

            wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundMask);

            bool jumping = !isGrounded;                       // 필요하면 || rb.velocity.y > 0.05f
            anim.SetBool("isJump", jumping);

            if (isGrounded) coyoteTimer = coyoteTime;
            else if (coyoteTimer > 0f) coyoteTimer -= Time.deltaTime;

           
            if (GetJumpDown()) bufferTimer = jumpBuffer;
            else if (bufferTimer > 0f) bufferTimer -= Time.deltaTime;

           
            if (bufferTimer > 0f && coyoteTimer > 0f)
            {
                bufferTimer = 0f;
                coyoteTimer = 0f;
                var v = rb.linearVelocity; v.y = 0f; rb.linearVelocity = v;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }

            if (GetJumpUp() && rb.linearVelocity.y > 0f)
            {
                MiniGames.Audio.AudioService.I.PlaySfx(MiniGames.Audio.SfxId.Jump);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * lowJumpCut);
            }
        }

        bool GetJumpDown()
        {
#if ENABLE_INPUT_SYSTEM
            return UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame
                || UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.upArrowKey.wasPressedThisFrame
                || UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame
                || UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0);
#endif
        }

        bool GetJumpUp()
        {
#if ENABLE_INPUT_SYSTEM
            return UnityEngine.InputSystem.Keyboard.current != null && (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasReleasedThisFrame
                   || UnityEngine.InputSystem.Keyboard.current.upArrowKey.wasReleasedThisFrame)
                   || UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasReleasedThisFrame;
#else
            return Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow) || Input.GetMouseButtonUp(0);
#endif
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & obstacleMask) != 0)
            {
                MiniGames.Audio.AudioService.I.PlaySfx(MiniGames.Audio.SfxId.Hit);
                anim.SetBool("isDie", true);
                DinoRunGameMode.I.OnPlayerDied();
            }
        }

        void OnDrawGizmosSelected()
        {
            if (groundCheck)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
            }
        }
    }
}
