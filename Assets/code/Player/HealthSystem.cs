using UnityEngine;

/// <summary>
/// Hệ thống quản lý máu - Điều khiển máu và hiển thị tim của người chơi
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5; // Máu tối đa
    [SerializeField] private float currentHealth = 5f; // Máu hiện tại (dùng float để hỗ trợ nửa tim)
    
    [Header("Damage Cooldown")]
    [SerializeField] private float damageCooldown = 1.5f; // Thời gian hồi chiêu nhận sát thương (giây) - Sẽ được thay thế bởi PlayerInvincibility
    
    [Header("Heart Object References")]
    [SerializeField] private Transform heartParent; // Đối tượng cha Heart
    
    [Header("Death System")]
    [SerializeField] private PlayerMoveNew playerMove; // Tham chiếu bộ điều khiển người chơi
    
    [Header("Invincibility System")]
    [SerializeField] private PlayerInvincibility playerInvincibility; // Tham chiếu hệ thống bất tử
    
    // Mảng đối tượng tim
    private GameObject[] fullHearts;
    private GameObject[] halfHearts;
    private GameObject[] emptyHearts;
    
    // Biến hồi chiêu sát thương
    private float lastDamageTime = 0f;
    private bool canTakeDamage = true;
    
    // Sự kiện
    public System.Action<float> OnHealthChanged; // Sự kiện thay đổi máu
    public System.Action OnPlayerDeath; // Sự kiện người chơi chết
    
    private void Awake()
    {
        // Tự động tìm đối tượng cha Heart
        if (heartParent == null)
        {
            heartParent = transform.Find("Heart");
            if (heartParent == null)
            {
                Debug.LogError("Không tìm thấy đối tượng cha Heart! Hãy đảm bảo đối tượng Heart là con của Player.");
                return;
            }
        }
        
        // Tự động lấy tham chiếu PlayerMoveNew
        if (playerMove == null)
        {
            playerMove = GetComponent<PlayerMoveNew>();
        }
        
        // Tự động lấy tham chiếu PlayerInvincibility
        if (playerInvincibility == null)
        {
            playerInvincibility = GetComponent<PlayerInvincibility>();
        }
        
        // Khởi tạo mảng tim
        InitializeHeartArrays();
        
        // Thiết lập máu ban đầu
        currentHealth = maxHealth;
    }
    
    private void Start()
    {
        // Khởi tạo trạng thái hiển thị tim
        UpdateHeartDisplay();
    }
    
    private void Update()
    {
        // Kiểm tra hồi chiêu sát thương
        if (!canTakeDamage && Time.time - lastDamageTime >= damageCooldown)
        {
            canTakeDamage = true;
        }
    }
    
    /// <summary>
    /// Khởi tạo mảng đối tượng tim
    /// </summary>
    private void InitializeHeartArrays()
    {
        fullHearts = new GameObject[maxHealth];
        halfHearts = new GameObject[maxHealth];
        emptyHearts = new GameObject[maxHealth];
        
        // Tìm tất cả đối tượng tim
        for (int i = 0; i < maxHealth; i++)
        {
            int heartIndex = i + 1; // Unity đánh số từ 1
            
            // Tìm Full Heart
            fullHearts[i] = heartParent.Find($"Full Heart {heartIndex}")?.gameObject;
            if (fullHearts[i] == null)
            {
                Debug.LogWarning($"Không tìm thấy đối tượng Full Heart {heartIndex}!");
            }
            
            // Tìm Half Heart
            halfHearts[i] = heartParent.Find($"Half Heart {heartIndex}")?.gameObject;
            if (halfHearts[i] == null)
            {
                Debug.LogWarning($"Không tìm thấy đối tượng Half Heart {heartIndex}!");
            }
            
            // Tìm Empty Heart
            emptyHearts[i] = heartParent.Find($"Emty Heart {heartIndex}")?.gameObject;
            if (emptyHearts[i] == null)
            {
                Debug.LogWarning($"Không tìm thấy đối tượng Emty Heart {heartIndex}!");
            }
        }
    }
    
    /// <summary>
    /// Nhận sát thương (mỗi lần giảm 0.5, tức là nửa tim)
    /// </summary>
    /// <param name="damage">Giá trị sát thương (0.5 = nửa tim)</param>
    public void TakeDamage(float damage = 0.5f)
    {
        // Guard clauses: kiểm tra điều kiện không hợp lệ
        if (currentHealth <= 0) return; // Đã chết
        if (!canTakeDamage) return; // Đang trong thời gian hồi chiêu
        
        // Giảm máu và clamp về 0
        currentHealth = Mathf.Max(0, currentHealth - damage);
        
        // Kích hoạt hồi chiêu sát thương
        canTakeDamage = false;
        lastDamageTime = Time.time;
        
        // Kích hoạt hệ thống bất tử và hiệu ứng nhấp nháy
        if (playerInvincibility != null)
        {
            playerInvincibility.StartInvincibility();
        }
        
        // Cập nhật hiển thị tim
        UpdateHeartDisplay();
        
        // Kích hoạt sự kiện thay đổi máu
        OnHealthChanged?.Invoke(currentHealth);
        
        // Kiểm tra có chết không
        if (currentHealth <= 0)
        {
            OnPlayerDeath?.Invoke();
            TriggerDeathAnimation();
        }
    }
    
    /// <summary>
    /// Hồi máu
    /// </summary>
    /// <param name="healAmount">Lượng hồi máu</param>
    public void Heal(float healAmount)
    {
        if (currentHealth >= maxHealth) return; // Máu đã đầy
        
        currentHealth = Mathf.Min(maxHealth, currentHealth + healAmount);
        
        // Cập nhật hiển thị tim
        UpdateHeartDisplay();
        
        // Kích hoạt sự kiện thay đổi máu
        OnHealthChanged?.Invoke(currentHealth);
    }
    
    /// <summary>
    /// Cập nhật trạng thái hiển thị tim
    /// </summary>
    private void UpdateHeartDisplay()
    {
        for (int i = 0; i < maxHealth; i++)
        {
            bool fullHeartActive = false;
            bool halfHeartActive = false;
            bool emptyHeartActive = false;
            
            float heartValue = currentHealth - i; // Giá trị của tim hiện tại
            
            if (heartValue >= 1f)
            {
                // Tim đầy đủ
                fullHeartActive = true;
            }
            else if (heartValue >= 0.5f)
            {
                // Nửa tim
                halfHeartActive = true;
            }
            else
            {
                // Tim trống
                emptyHeartActive = true;
            }
            
            // Thiết lập trạng thái hiển thị tim
            if (fullHearts[i] != null)
                fullHearts[i].SetActive(fullHeartActive);
            if (halfHearts[i] != null)
                halfHearts[i].SetActive(halfHeartActive);
            if (emptyHearts[i] != null)
                emptyHearts[i].SetActive(emptyHeartActive);
        }
    }
    
    /// <summary>
    /// Kích hoạt animation chết
    /// </summary>
    private void TriggerDeathAnimation()
    {
        if (playerMove != null)
        {
            playerMove.ChangeToDeathState();
        }
    }
    
    /// <summary>
    /// Reset máu về giá trị tối đa
    /// </summary>
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHeartDisplay();
        OnHealthChanged?.Invoke(currentHealth);
    }
    
    /// <summary>
    /// Lấy máu hiện tại
    /// </summary>
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    /// <summary>
    /// Lấy máu tối đa
    /// </summary>
    public int GetMaxHealth()
    {
        return maxHealth;
    }
    
    /// <summary>
    /// Kiểm tra có chết không
    /// </summary>
    public bool IsDead()
    {
        return currentHealth <= 0;
    }
    
    /// <summary>
    /// Kiểm tra có thể nhận sát thương không
    /// </summary>
    /// <returns>Có thể nhận sát thương không</returns>
    public bool CanTakeDamage()
    {
        // Ưu tiên sử dụng PlayerInvincibility nếu có
        if (playerInvincibility != null)
        {
            return playerInvincibility.CanTakeDamage();
        }
        
        // Fallback về hệ thống cũ nếu không có PlayerInvincibility
        return canTakeDamage;
    }
    
    /// <summary>
    /// Thiết lập thời gian hồi chiêu sát thương
    /// </summary>
    /// <param name="cooldown">Thời gian hồi chiêu mới (giây)</param>
    public void SetDamageCooldown(float cooldown)
    {
        damageCooldown = cooldown;
    }
    
    /// <summary>
    /// Lấy thời gian hồi chiêu sát thương
    /// </summary>
    /// <returns>Thời gian hồi chiêu hiện tại</returns>
    public float GetDamageCooldown()
    {
        return damageCooldown;
    }
    
    /// <summary>
    /// Reset hồi chiêu sát thương (cho phép nhận sát thương ngay lập tức)
    /// </summary>
    public void ResetDamageCooldown()
    {
        canTakeDamage = true;
        lastDamageTime = 0f;
    }
}
