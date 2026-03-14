using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Gây sát thương từ Flame Attack lên Enemy thông qua Polygon Collider 2D
/// Gắn script này vào các GameObject Flame Attack Lv1 và Flame Attack Max
/// </summary>
[RequireComponent(typeof(PolygonCollider2D))]
public class FlameAttackDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float damagePerHit = 30f; // Sát thương mỗi lần hit (tự động tính theo level)
    [SerializeField] private float damageInterval = 0.2f; // Khoảng thời gian giữa các lần gây damage (giây)
    [SerializeField] private int flameLevel = 1; // Level của flame (1-4), được set từ FlameAttackManager
    
    [Header("Burn Effect - Chỉ Lv Max")]
    [SerializeField] private bool applyBurnEffect = false; // Chỉ bật cho Lv Max (level 4)
    [SerializeField] private float burnDamagePercent = 0.2f; // 20% damage tấn công
    [SerializeField] private float burnTickInterval = 0.5f; // 0.5 giây = 2 lần/giây
    [SerializeField] private float burnDuration = 3f; // Thời gian đốt 3 giây
    
    [Header("Damage Calculation - Base on Enemy Small HP")]
    [SerializeField] private float enemySmallBaseHP = 40f; // HP cơ bản của Enemy Small
    [SerializeField] private float baseDamagePercent = 0.75f; // Lv1 = 75% HP Enemy Small
    [SerializeField] private float damageIncreasePerLevel = 0.15f; // Tăng 15% mỗi level (Lv2, Lv3)
    [SerializeField] private float maxLevelDamageBonus = 0.25f; // Lv Max tăng thêm 25%
    
    [Header("Collider Settings")]
    [SerializeField] private PolygonCollider2D polygonCollider;
    [SerializeField] private bool isTrigger = true; // Sử dụng trigger collision
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = false;
    
    // Tracking enemies đã hit để tránh spam damage
    private Dictionary<EnemyController, float> enemyLastHitTime = new Dictionary<EnemyController, float>();
    private HashSet<Collider2D> enemiesInRange = new HashSet<Collider2D>();
    
    private void Awake()
    {
        // Tự động lấy PolygonCollider2D
        if (polygonCollider == null)
        {
            polygonCollider = GetComponent<PolygonCollider2D>();
        }
        
        // Đảm bảo collider được cấu hình đúng
        if (polygonCollider != null)
        {
            polygonCollider.isTrigger = isTrigger;
        }
        else
        {
            Debug.LogError($"FlameAttackDamage on {gameObject.name}: Không tìm thấy PolygonCollider2D!");
        }
        
        // Tính toán damage dựa theo level
        CalculateDamageByLevel();
    }
    
    /// <summary>
    /// Tính toán damage theo level của flame
    /// Lv1: 75% HP Enemy Small = 30
    /// Lv2: 30 + 15% = 34.5
    /// Lv3: 34.5 + 15% = 39.675
    /// Lv Max: 39.675 + 25% = 49.59 + burn effect
    /// </summary>
    private void CalculateDamageByLevel()
    {
        // Base damage = 75% HP của Enemy Small
        float baseDamage = enemySmallBaseHP * baseDamagePercent;
        
        switch (flameLevel)
        {
            case 1:
                // Lv1: 75% HP = 30
                damagePerHit = baseDamage;
                applyBurnEffect = false;
                break;
                
            case 2:
                // Lv2: base + 15% = 34.5
                damagePerHit = baseDamage * (1f + damageIncreasePerLevel);
                applyBurnEffect = false;
                break;
                
            case 3:
                // Lv3: Lv2 + 15% = 39.675
                damagePerHit = baseDamage * (1f + damageIncreasePerLevel) * (1f + damageIncreasePerLevel);
                applyBurnEffect = false;
                break;
                
            case 4:
                // Lv Max: Lv3 + 25% = 49.59 + burn
                damagePerHit = baseDamage * (1f + damageIncreasePerLevel) * (1f + damageIncreasePerLevel) * (1f + maxLevelDamageBonus);
                applyBurnEffect = true; // Chỉ Lv Max mới có burn
                break;
                
            default:
                damagePerHit = baseDamage;
                applyBurnEffect = false;
                break;
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"FlameAttackDamage Level {flameLevel}: Damage = {damagePerHit:F2}, Burn = {applyBurnEffect}");
        }
    }
    
    private void OnEnable()
    {
        // Reset tracking khi flame attack được bật
        enemyLastHitTime.Clear();
        enemiesInRange.Clear();
        
        if (showDebugInfo)
        {
            Debug.Log($"FlameAttackDamage: {gameObject.name} enabled");
        }
    }
    
    private void OnDisable()
    {
        // Clear tracking khi flame attack bị tắt
        enemyLastHitTime.Clear();
        enemiesInRange.Clear();
    }
    
    private void Update()
    {
        // Liên tục gây damage cho enemies trong vùng
        DamageEnemiesInRange();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra có phải enemy không
        if (other.CompareTag("Enemy"))
        {
            enemiesInRange.Add(other);
            
            // Gây damage ngay lập tức khi enemy vào vùng
            TryDamageEnemy(other);
            
            if (showDebugInfo)
            {
                Debug.Log($"FlameAttackDamage: Enemy {other.name} entered flame zone");
            }
        }
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        // Đảm bảo enemy vẫn trong tracking
        if (other.CompareTag("Enemy"))
        {
            enemiesInRange.Add(other);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        // Xóa enemy khỏi tracking khi rời vùng
        if (other.CompareTag("Enemy"))
        {
            enemiesInRange.Remove(other);
            
            if (showDebugInfo)
            {
                Debug.Log($"FlameAttackDamage: Enemy {other.name} exited flame zone");
            }
        }
    }
    
    /// <summary>
    /// Gây damage cho tất cả enemies trong vùng
    /// </summary>
    private void DamageEnemiesInRange()
    {
        // Tạo list tạm để tránh modify collection trong loop
        List<Collider2D> enemiesToRemove = new List<Collider2D>();
        
        // QUAN TRỌNG: Tạo copy của collection để tránh "Collection was modified" exception
        // Vì OnTriggerExit2D có thể xảy ra đồng thời khi enemy bị destroy
        var enemiesCopy = enemiesInRange.ToList();
        
        foreach (var enemyCollider in enemiesCopy)
        {
            // Kiểm tra enemy còn tồn tại không
            if (enemyCollider == null)
            {
                enemiesToRemove.Add(enemyCollider);
                continue;
            }
            
            // Thử gây damage
            if (!TryDamageEnemy(enemyCollider))
            {
                // Nếu không gây được damage (enemy đã chết), xóa khỏi tracking
                enemiesToRemove.Add(enemyCollider);
            }
        }
        
        // Xóa enemies không còn hợp lệ
        foreach (var enemy in enemiesToRemove)
        {
            enemiesInRange.Remove(enemy);
        }
    }
    
    /// <summary>
    /// Thử gây damage cho một enemy
    /// </summary>
    /// <returns>True nếu gây damage thành công, False nếu không thể gây damage</returns>
    private bool TryDamageEnemy(Collider2D enemyCollider)
    {
        if (enemyCollider == null) return false;
        
        // Lấy EnemyController
        EnemyController enemy = enemyCollider.GetComponent<EnemyController>();
        if (enemy == null) return false;
        
        // Kiểm tra enemy còn sống không
        if (!enemy.IsAlive) return false;
        
        // Kiểm tra cooldown damage
        if (enemyLastHitTime.ContainsKey(enemy))
        {
            float timeSinceLastHit = Time.time - enemyLastHitTime[enemy];
            if (timeSinceLastHit < damageInterval)
            {
                return true; // Vẫn track enemy nhưng chưa gây damage
            }
        }
        
        // Gây damage
        enemy.TakeDamage(damagePerHit);
        enemyLastHitTime[enemy] = Time.time;
        
        // Áp dụng hiệu ứng đốt (chỉ Lv Max)
        if (applyBurnEffect && flameLevel == 4)
        {
            // Burn damage = 20% attack damage
            float totalBurnDamage = damagePerHit * burnDamagePercent;
            
            // Tính damage mỗi tick
            // Duration 3 giây, tick mỗi 0.5 giây = 6 ticks
            int totalTicks = Mathf.CeilToInt(burnDuration / burnTickInterval);
            float burnDamagePerTick = totalBurnDamage / totalTicks;
            
            enemy.ApplyBurn(burnDamagePerTick, burnTickInterval, burnDuration);
            
            if (showDebugInfo)
            {
                Debug.Log($"FlameAttackDamage: Applied burn - Total: {totalBurnDamage:F2}, Per Tick: {burnDamagePerTick:F2}, Ticks: {totalTicks}");
            }
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"FlameAttackDamage Lv{flameLevel}: Dealt {damagePerHit:F2} damage to {enemy.name}");
        }
        
        return true;
    }
    
    /// <summary>
    /// Thiết lập level của flame và tự động tính lại damage
    /// </summary>
    public void SetFlameLevel(int level)
    {
        flameLevel = Mathf.Clamp(level, 1, 4);
        CalculateDamageByLevel();
    }
    
    /// <summary>
    /// Thiết lập damage per hit (manual override)
    /// </summary>
    public void SetDamagePerHit(float damage)
    {
        damagePerHit = Mathf.Max(0f, damage);
    }
    
    /// <summary>
    /// Thiết lập damage interval
    /// </summary>
    public void SetDamageInterval(float interval)
    {
        damageInterval = Mathf.Max(0.1f, interval);
    }
    
    /// <summary>
    /// Lấy damage hiện tại
    /// </summary>
    public float GetCurrentDamage()
    {
        return damagePerHit;
    }
    
    /// <summary>
    /// Lấy level hiện tại
    /// </summary>
    public int GetFlameLevel()
    {
        return flameLevel;
    }
    
    /// <summary>
    /// Lấy số lượng enemies hiện đang trong vùng flame
    /// </summary>
    public int GetEnemyCount()
    {
        return enemiesInRange.Count;
    }
    
    private void OnDrawGizmosSelected()
    {
        // Vẽ vùng damage trong Scene view
        if (polygonCollider != null && polygonCollider.enabled)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f); // Màu cam trong suốt
            
            // Vẽ outline của polygon collider
            Vector2[] points = polygonCollider.points;
            if (points.Length > 0)
            {
                for (int i = 0; i < points.Length; i++)
                {
                    Vector2 start = transform.TransformPoint(points[i]);
                    Vector2 end = transform.TransformPoint(points[(i + 1) % points.Length]);
                    Gizmos.DrawLine(start, end);
                }
            }
        }
    }
}

