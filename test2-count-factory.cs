using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("Spawn Area")]
    public Transform spawnAreaCenter;
    public Vector2 spawnAreaSize = new Vector2(10f, 10f);

    [Header("Predefined Enemy Configurations")]

    private EnemyConfig goblinGrunt;
    private EnemyConfig goblinWarrior;
    private EnemyConfig goblinScout;
    private EnemyConfig goblinBrute;

    private EnemyConfig goblinRunner;
    private EnemyConfig goblinAssassin;
    private EnemyConfig goblinBerserker;

    private EnemyConfig goblinTank;
    private EnemyConfig goblinJuggernaut;
    private EnemyConfig goblinCrusher;

    private EnemyConfig goblinChampion;
    private EnemyConfig goblinKing;

    private Dictionary<string, EnemyConfig> enemyConfigs;

    private void Awake()
    {
        InitializeConfigs();
    }

    private void InitializeConfigs()
    {
        goblinGrunt = new EnemyConfig(5, 2f, 1);
        goblinWarrior = new EnemyConfig(7, 2f, 2);
        goblinScout = new EnemyConfig(4, 2.5f, 1) { weaponRange = 0.7f, attackCooldown = 1.8f };
        goblinBrute = new EnemyConfig(8, 1.8f, 2) { weaponRange = 0.9f, attackCooldown = 2.2f };

        goblinRunner = new EnemyConfig(3, 4f, 1) { weaponRange = 0.7f, attackCooldown = 1.5f, playerDetectRange = 6f };
        goblinAssassin = new EnemyConfig(4, 4.5f, 3) { attackCooldown = 2.5f, playerDetectRange = 6f };
        goblinBerserker = new EnemyConfig(6, 3.5f, 2) { attackCooldown = 1.2f, playerDetectRange = 5.5f };

        goblinTank = new EnemyConfig(12, 1.5f, 2) { weaponRange = 0.9f, attackCooldown = 2.5f };
        goblinJuggernaut = new EnemyConfig(15, 1f, 3) { weaponRange = 1.0f, attackCooldown = 3f };
        goblinCrusher = new EnemyConfig(20, 0.8f, 4) { weaponRange = 1.2f, attackCooldown = 3.5f };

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

        enemyConfigs = new Dictionary<string, EnemyConfig>
        {
            { "Grunt", goblinGrunt },
            { "Warrior", goblinWarrior },
            { "Scout", goblinScout },
            { "Brute", goblinBrute },
            { "Runner", goblinRunner },
            { "Assassin", goblinAssassin },
            { "Berserker", goblinBerserker },
            { "Tank", goblinTank },
            { "Juggernaut", goblinJuggernaut },
            { "Crusher", goblinCrusher },
            { "Champion", goblinChampion },
            { "King", goblinKing }
        };
    }

    public List<string> GetAllEnemyTypes()
    {
        return new List<string>(enemyConfigs.Keys);
    }

    public EnemyConfig GetEnemyConfig(string enemyType)
    {
        if (enemyConfigs.ContainsKey(enemyType))
        {
            return enemyConfigs[enemyType];
        }
        Debug.LogError($"Enemy type '{enemyType}' not found!");
        return null;
    }

    public EnemyConfig GetRandomEnemyConfig()
    {
        List<EnemyConfig> configs = new List<EnemyConfig>(enemyConfigs.Values);
        return configs[Random.Range(0, configs.Count)];
    }

    public GameObject CreateEnemy(EnemyConfig config, Vector2? customPosition = null)
    {
        Vector2 spawnPosition = customPosition ?? GetRandomSpawnPosition();

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        ConfigureEnemyComponents(enemy, config);

        return enemy;
    }

    public void CreateEnemies(EnemyConfig config, int count)
    {
        for (int i = 0; i < count; i++)
        {
            CreateEnemy(config);
        }
    }

    public GameObject CreateEnemyByType(string enemyType, Vector2? customPosition = null)
    {
        EnemyConfig config = GetEnemyConfig(enemyType);
        if (config != null)
        {
            return CreateEnemy(config, customPosition);
        }
        return null;
    }

    public void CreateEnemiesByType(string enemyType, int count)
    {
        EnemyConfig config = GetEnemyConfig(enemyType);
        if (config != null)
        {
            CreateEnemies(config, count);
        }
    }

    public void CreateRandomEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            EnemyConfig randomConfig = GetRandomEnemyConfig();
            CreateEnemy(randomConfig);
        }
    }

    private void ConfigureEnemyComponents(GameObject enemy, EnemyConfig config)
    {
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = config.maxHealth;
            healthComponent.currentHealth = config.maxHealth;
        }

        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = config.speed;
            movementComponent.attackRange = config.attackRange;
            movementComponent.attackCooldown = config.attackCooldown;
            movementComponent.playerDetectRange = config.playerDetectRange;
        }

        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = config.damage;
            combatComponent.weaponRange = config.weaponRange;
            combatComponent.knockbackForce = config.knockbackForce;
            combatComponent.knockbackTime = config.knockbackTime;
        }
    }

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

    private void OnDrawGizmosSelected()
    {
        if (spawnAreaCenter != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(spawnAreaCenter.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
        }
    }
}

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


    public EnemyConfig() { }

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

public class EnemySpawnManager : MonoBehaviour
{
    public EnemyFactory factory;

    public void SpawnEnemyWithFactory(string enemyType, int count = 1)
    {
        if (factory == null)
        {
            Debug.LogError("Factory reference not set!");
            return;
        }


        for (int i = 0; i < count; i++)
        {
            factory.CreateEnemiesByType(enemyType, count);
        }
    }
}