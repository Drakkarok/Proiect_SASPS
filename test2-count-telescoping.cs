using UnityEngine;

public class TelescopingEnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("Spawn Area")]
    public Transform spawnAreaCenter;
    public Vector2 spawnAreaSize = new Vector2(10f, 10f);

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

    public GameObject SpawnGoblinChampion()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEliteEnemy(enemy, 10, 2.5f, 3, 1.0f, 1.8f, 7f, 1.2f, 25f, 0.2f);
        return enemy;
    }

    public GameObject SpawnGoblinKing()
    {
        GameObject enemy = Instantiate(enemyPrefab, GetRandomSpawnPosition(), Quaternion.identity);
        ConfigureEliteEnemy(enemy, 25, 2f, 5, 1.3f, 2f, 8f, 1.2f, 30f, 0.25f);
        return enemy;
    }

    private void ConfigureEnemy(GameObject enemy, int health, float speed, int damage,
                                float weaponRange, float attackCooldown, float detectRange,
                                float attackRange)
    {
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = health;
            healthComponent.currentHealth = health;
        }

        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = speed;
            movementComponent.attackRange = attackRange;
            movementComponent.attackCooldown = attackCooldown;
            movementComponent.playerDetectRange = detectRange;
        }

        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = damage;
            combatComponent.weaponRange = weaponRange;
            combatComponent.knockbackForce = 20f;
            combatComponent.knockbackTime = 0.15f;
        }
    }

    private void ConfigureEliteEnemy(GameObject enemy, int health, float speed, int damage,
                                     float weaponRange, float attackCooldown, float detectRange,
                                     float attackRange, float knockbackForce, float knockbackTime)
    {
        Enemy_Health healthComponent = enemy.GetComponent<Enemy_Health>();
        if (healthComponent != null)
        {
            healthComponent.maxHealth = health;
            healthComponent.currentHealth = health;
        }

        Enemy_Movement movementComponent = enemy.GetComponent<Enemy_Movement>();
        if (movementComponent != null)
        {
            movementComponent.speed = speed;
            movementComponent.attackRange = attackRange;
            movementComponent.attackCooldown = attackCooldown;
            movementComponent.playerDetectRange = detectRange;
        }

        Enemy_Combat combatComponent = enemy.GetComponent<Enemy_Combat>();
        if (combatComponent != null)
        {
            combatComponent.damage = damage;
            combatComponent.weaponRange = weaponRange;
            combatComponent.knockbackForce = knockbackForce;
            combatComponent.knockbackTime = knockbackTime;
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
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(spawnAreaCenter.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
        }
    }
}

public class EnemySpawnManager : MonoBehaviour
{
    public TelescopingEnemySpawner telescopingSpawner;

    public void SpawnEnemyWithTelescoping(string enemyType, int count = 1)
    {
        if (telescopingSpawner == null)
        {
            Debug.LogError("Telescoping spawner reference not set!");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            switch (enemyType)
            {
                // Basic Tier
                case "Grunt":
                    telescopingSpawner.SpawnGoblinGrunt();
                    break;
                case "Warrior":
                    telescopingSpawner.SpawnGoblinWarrior();
                    break;
                case "Scout":
                    telescopingSpawner.SpawnGoblinScout();
                    break;
                case "Brute":
                    telescopingSpawner.SpawnGoblinBrute();
                    break;

                // Fast Tier
                case "Runner":
                    telescopingSpawner.SpawnGoblinRunner();
                    break;
                case "Assassin":
                    telescopingSpawner.SpawnGoblinAssassin();
                    break;
                case "Berserker":
                    telescopingSpawner.SpawnGoblinBerserker();
                    break;

                // Tank Tier
                case "Tank":
                    telescopingSpawner.SpawnGoblinTank();
                    break;
                case "Juggernaut":
                    telescopingSpawner.SpawnGoblinJuggernaut();
                    break;
                case "Crusher":
                    telescopingSpawner.SpawnGoblinCrusher();
                    break;

                // Elite Tier
                case "Champion":
                    telescopingSpawner.SpawnGoblinChampion();
                    break;
                case "King":
                    telescopingSpawner.SpawnGoblinKing();
                    break;

                default:
                    Debug.LogError($"Enemy type '{enemyType}' not recognized!");
                    break;
            }
        }
    }

}