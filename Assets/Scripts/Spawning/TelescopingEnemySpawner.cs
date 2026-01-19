using UnityEngine;

// Telescoping Constructor Pattern Implementation for Enemy Creation

public class TelescopingEnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab; // Assign your Goblin prefab here

    [Header("Spawn Area")]
    public Transform spawnAreaCenter;
    public Vector2 spawnAreaSize = new Vector2(10f, 10f);

    // BASIC TIER - 4 enemy types
    public GameObject SpawnGoblinGrunt()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 5, 2f, 1, 0.8f, 2f, 5f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinWarrior()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 7, 2f, 2, 0.8f, 2f, 5f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinScout()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 4, 2.5f, 1, 0.7f, 1.8f, 5f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinBrute()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 8, 1.8f, 2, 0.9f, 2.2f, 5f, 1.2f);
        return enemy;
    }

    // FAST TIER - 3 enemy types
    public GameObject SpawnGoblinRunner()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 3, 4f, 1, 0.7f, 1.5f, 6f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinAssassin()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 4, 4.5f, 3, 0.8f, 2.5f, 6f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinBerserker()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 6, 3.5f, 2, 0.8f, 1.2f, 5.5f, 1.2f);
        return enemy;
    }

    // TANK TIER - 3 enemy types
    public GameObject SpawnGoblinTank()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 12, 1.5f, 2, 0.9f, 2.5f, 5f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinJuggernaut()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 15, 1f, 3, 1.0f, 3f, 5f, 1.2f);
        return enemy;
    }

    public GameObject SpawnGoblinCrusher()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEnemy(enemy, 20, 0.8f, 4, 1.2f, 3.5f, 5f, 1.2f);
        return enemy;
    }

    // ELITE TIER - 2 enemy types
    public GameObject SpawnGoblinChampion()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        // Elite enemies need custom knockback, so we need a different configuration method
        ConfigureEliteEnemy(enemy, 10, 2.5f, 3, 1.0f, 1.8f, 7f, 1.2f, 25f, 0.2f);
        return enemy;
    }

    public GameObject SpawnGoblinKing()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEliteEnemy(enemy, 25, 2f, 5, 1.3f, 2f, 8f, 1.2f, 30f, 0.25f);
        return enemy;
    }


    // CONFIGURATION METHODS - The Telescoping Nightmare
    // Basic configuration method with 7 parameters
    private void ConfigureEnemy(GameObject enemy, int health, float speed, int damage,
                                float weaponRange, float attackCooldown, float detectRange,
                                float attackRange)
    {
        // Configure Health
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = health;
            healthComponent.currentHealth = health;
        }

        // Configure Movement
        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = speed;
            movementComponent.attackRange = attackRange;
            movementComponent.attackCooldown = attackCooldown;
            movementComponent.playerDetectRange = detectRange;
        }

        // Configure Combat - using default knockback values
        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = damage;
            combatComponent.weaponRange = weaponRange;
            combatComponent.knockbackForce = 20f; // Hardcoded default
            combatComponent.knockbackTime = 0.15f; // Hardcoded default
        }
    }

    // Elite configuration method with 9 parameters
    // This is what happens when you need more parameters for some enemies
    private void ConfigureEliteEnemy(GameObject enemy, int health, float speed, int damage,
                                     float weaponRange, float attackCooldown, float detectRange,
                                     float attackRange, float knockbackForce, float knockbackTime)
    {
        // Configure Health
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = health;
            healthComponent.currentHealth = health;
        }

        // Configure Movement
        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = speed;
            movementComponent.attackRange = attackRange;
            movementComponent.attackCooldown = attackCooldown;
            movementComponent.playerDetectRange = detectRange;
        }

        // Configure Combat - with custom knockback
        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = damage;
            combatComponent.weaponRange = weaponRange;
            combatComponent.knockbackForce = knockbackForce;
            combatComponent.knockbackTime = knockbackTime;
        }
    }

    // PROBLEM: What if we want to add ONE more parameter, like "experience points"?
    // We'd need to:
    // 1. Update BOTH ConfigureEnemy methods (2 methods)
    // 2. Update ALL 12 Spawn methods (12 methods)
    // That's 14 methods to change for ONE new parameter!
    // With the Factory pattern, we'd only change EnemyConfig (1 class) and EnemyFactory (1 method)

    private Vector2 GetRandomSpawnPosition()
    {
        if (spawnAreaCenter == null)
        {
            Debug.LogWarning("Spawn area center not set! Using (0,0)");
            return Vector2.zero;
        }

        float randomX = Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f);
        float randomY = Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f);

        return (Vector2)spawnAreaCenter.position + new Vector2(randomX, randomY);
    }

    // Visualize the spawn area in the editor
    private void OnDrawGizmosSelected()
    {
        if (spawnAreaCenter != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(spawnAreaCenter.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
        }
    }
}