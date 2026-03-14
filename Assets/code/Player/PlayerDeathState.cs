using UnityEngine;

/// <summary>
/// Trạng thái Death - chỉ chạy 1 lần, khóa điều khiển và animation khác
/// </summary>
public class PlayerDeathState : MonoBehaviour, IState
{
    [Header("Animator Parameters")]
    [SerializeField] private string triggerDeath = "Death"; // Trigger trong Animator

    private PlayerMoveNew playerMove;
    private Animator animator;
    private Rigidbody2D rb;
    private bool hasPlayed; // đảm bảo chỉ chạy 1 lần

    private void Awake()
    {
        playerMove = GetComponentInParent<PlayerMoveNew>();
        animator = GetComponentInParent<Animator>();
        rb = GetComponentInParent<Rigidbody2D>();
    }

    public void Enter()
    {
        if (hasPlayed) return;

        // Đánh dấu đã chạy death logic để tránh chạy lại
        hasPlayed = true;

        // Dừng hẳn di chuyển và input
        if (playerMove != null)
        {
            playerMove.StopMovement();
            // Giữ nguyên hướng hiện tại: không đảo lại, chỉ áp dụng lại flip theo FacingDirection
            playerMove.ApplyFlipForCurrentDirection();
            // Ẩn weapon khi chết
            playerMove.SetWeaponActive(false);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Kích hoạt trigger Death
        if (animator != null && !string.IsNullOrEmpty(triggerDeath))
        {
            // Tắt các bool để ngăn Idle/Move
            animator.SetBool("idle", false);
            animator.SetBool("move", false);
            animator.ResetTrigger(triggerDeath);
            animator.SetTrigger(triggerDeath);
        }
    }

    public void Update()
    {
        // Không làm gì; để Animator tự phát clip death cho đến hết
    }

    public void FixedUpdate()
    {
        // Không xử lý physics khi chết
    }

    public void Exit()
    {
        // Không tự thoát state; việc chơi lại game sẽ reload scene hoặc reset state bên ngoài
        // hasPlayed đã được set trong Enter(), không cần set lại ở đây
    }
}


