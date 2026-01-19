using UnityEngine;

/// Configuration class for enemy stats.
/// Used by the Factory pattern to create enemies with custom parameters.
/// All parameters have sensible defaults that can be overridden.
/// 
[System.Serializable]
public class EnemyConfig
{
    [Header("Health")]
    public int maxHealth = 5;

    [Header("Movement")]
    public float speed = 2f;
    public float playerDetectRange = 5f;
    public float attackRange = 1.2f;

    [Header("Combat")]
    public int damage = 1;
    public float weaponRange = 0.8f;
    public float attackCooldown = 2f;

    [Header("Knockback")]
    public float knockbackForce = 20f;
    public float knockbackTime = 0.15f;

    // Constructor with all defaults
    public EnemyConfig() { }

    // Constructor with commonly changed parameters for convenience
    public EnemyConfig(int maxHealth, float speed, int damage)
    {
        this.maxHealth = maxHealth;
        this.speed = speed;
        this.damage = damage;
    }

    // Full constructor if you want to specify everything
    public EnemyConfig(int maxHealth, float speed, int damage, float weaponRange,
                       float attackCooldown, float playerDetectRange, float attackRange,
                       float knockbackForce, float knockbackTime)
    {
        this.maxHealth = maxHealth;
        this.speed = speed;
        this.damage = damage;
        this.weaponRange = weaponRange;
        this.attackCooldown = attackCooldown;
        this.playerDetectRange = playerDetectRange;
        this.attackRange = attackRange;
        this.knockbackForce = knockbackForce;
        this.knockbackTime = knockbackTime;
    }
}