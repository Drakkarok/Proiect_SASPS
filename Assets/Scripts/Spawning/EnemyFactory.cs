using System.Collections.Generic;
using UnityEngine;

/// Factory Pattern Implementation for Enemy Creation

public class EnemyFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab; // Assign your Goblin prefab here

    [Header("Spawn Area")]
    public Transform spawnAreaCenter;
    public Vector2 spawnAreaSize = new Vector2(10f, 10f);

    [Header("Predefined Enemy Configurations")]

    // Basic Tier
    private EnemyConfig goblinGrunt;
    private EnemyConfig goblinWarrior;
    private EnemyConfig goblinScout;
    private EnemyConfig goblinBrute;

    // Fast Tier
    private EnemyConfig goblinRunner;
    private EnemyConfig goblinAssassin;
    private EnemyConfig goblinBerserker;

    // Tank Tier
    private EnemyConfig goblinTank;
    private EnemyConfig goblinJuggernaut;
    private EnemyConfig goblinCrusher;

    // Elite Tier
    private EnemyConfig goblinChampion;
    private EnemyConfig goblinKing;

    // Dictionary for easy access
    private Dictionary<string, EnemyConfig> enemyConfigs;

    private void Awake()
    {
        InitializeConfigs();
    }

    /// Initialize all enemy configurations
    private void InitializeConfigs()
    {
        // Basic Tier
        goblinGrunt = new EnemyConfig(5, 2f, 1);
        goblinWarrior = new EnemyConfig(7, 2f, 2);
        goblinScout = new EnemyConfig(4, 2.5f, 1) { weaponRange = 0.7f, attackCooldown = 1.8f };
        goblinBrute = new EnemyConfig(8, 1.8f, 2) { weaponRange = 0.9f, attackCooldown = 2.2f };

        // Fast Tier
        goblinRunner = new EnemyConfig(3, 4f, 1) { weaponRange = 0.7f, attackCooldown = 1.5f, playerDetectRange = 6f };
        goblinAssassin = new EnemyConfig(4, 4.5f, 3) { attackCooldown = 2.5f, playerDetectRange = 6f };
        goblinBerserker = new EnemyConfig(6, 3.5f, 2) { attackCooldown = 1.2f, playerDetectRange = 5.5f };

        // Tank Tier
        goblinTank = new EnemyConfig(12, 1.5f, 2) { weaponRange = 0.9f, attackCooldown = 2.5f };
        goblinJuggernaut = new EnemyConfig(15, 1f, 3) { weaponRange = 1.0f, attackCooldown = 3f };
        goblinCrusher = new EnemyConfig(20, 0.8f, 4) { weaponRange = 1.2f, attackCooldown = 3.5f };

        // Elite Tier (with custom knockback)
        goblinChampion = new EnemyConfig
        {
            maxHealth = 10,
            speed = 2.5f,
            damage = 3,
            weaponRange = 1.0f,
            attackCooldown = 1.8f,
            playerDetectRange = 7f,
            knockbackForce = 25f,
            knockbackTime = 0.2f
        };

        goblinKing = new EnemyConfig
        {
            maxHealth = 25,
            speed = 2f,
            damage = 5,
            weaponRange = 1.3f,
            attackCooldown = 2f,
            playerDetectRange = 8f,
            knockbackForce = 30f,
            knockbackTime = 0.25f
        };

        // Build dictionary for easy lookup
        enemyConfigs = new Dictionary<string, EnemyConfig>
        {
            // Basic Tier
            { "Grunt", goblinGrunt },
            { "Warrior", goblinWarrior },
            { "Scout", goblinScout },
            { "Brute", goblinBrute },
            
            // Fast Tier
            { "Runner", goblinRunner },
            { "Assassin", goblinAssassin },
            { "Berserker", goblinBerserker },
            
            // Tank Tier
            { "Tank", goblinTank },
            { "Juggernaut", goblinJuggernaut },
            { "Crusher", goblinCrusher },
            
            // Elite Tier
            { "Champion", goblinChampion },
            { "King", goblinKing }
        };
    }

    /// Gets all available enemy type names
    public List<string> GetAllEnemyTypes()
    {
        return new List<string>(enemyConfigs.Keys);
    }

    /// Gets a specific enemy config by type name
    public EnemyConfig GetEnemyConfig(string enemyType)
    {
        if (enemyConfigs.ContainsKey(enemyType))
        {
            return enemyConfigs[enemyType];
        }
        Debug.LogError($"Enemy type '{enemyType}' not found!");
        return null;
    }

    /// Gets a random enemy config
    public EnemyConfig GetRandomEnemyConfig()
    {
        List<EnemyConfig> configs = new List<EnemyConfig>(enemyConfigs.Values);
        return configs[Random.Range(0, configs.Count)];
    }

    /// Creates an enemy with the specified configuration.
    public GameObject CreateEnemy(EnemyConfig config, Vector2? customPosition = null)
    {
        // Determine spawn position
        Vector2 spawnPosition = customPosition ?? GetRandomSpawnPosition();

        // Instantiate the enemy
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        // Configure all components with the provided config
        ConfigureEnemyComponents(enemy, config);

        return enemy;
    }

    /// Spawns multiple enemies at once
    public void CreateEnemies(EnemyConfig config, int count)
    {
        for (int i = 0; i < count; i++)
        {
            CreateEnemy(config);
        }
    }

    /// Creates an enemy by type name (uses internal configs)
    public GameObject CreateEnemyByType(string enemyType, Vector2? customPosition = null)
    {
        EnemyConfig config = GetEnemyConfig(enemyType);
        if (config != null)
        {
            return CreateEnemy(config, customPosition);
        }
        return null;
    }

    /// Creates multiple enemies by type name
    public void CreateEnemiesByType(string enemyType, int count)
    {
        EnemyConfig config = GetEnemyConfig(enemyType);
        if (config != null)
        {
            CreateEnemies(config, count);
        }
    }

    /// Creates random enemies
    public void CreateRandomEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            EnemyConfig randomConfig = GetRandomEnemyConfig();
            CreateEnemy(randomConfig);
        }
    }

    /// Applies the configuration to all enemy components
    private void ConfigureEnemyComponents(GameObject enemy, EnemyConfig config)
    {
        // Configure Health
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = config.maxHealth;
            healthComponent.currentHealth = config.maxHealth;
        }

        // Configure Movement
        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = config.speed;
            movementComponent.attackRange = config.attackRange;
            movementComponent.attackCooldown = config.attackCooldown;
            movementComponent.playerDetectRange = config.playerDetectRange;
        }

        // Configure Combat
        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = config.damage;
            combatComponent.weaponRange = config.weaponRange;
            combatComponent.knockbackForce = config.knockbackForce;
            combatComponent.knockbackTime = config.knockbackTime;
        }
    }


    /// Returns a random position within the spawn area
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


    /// Visualize the spawn area in the editor
    private void OnDrawGizmosSelected()
    {
        if (spawnAreaCenter != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(spawnAreaCenter.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
        }
    }
}