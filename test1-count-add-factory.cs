[System.Serializable]
public class EnemyConfig
{
    // ... default enemy_config
}

// ----------- SPAWNER MANAGER
public class EnemySpawnManager : MonoBehaviour
{
    public EnemyFactory factory;

    public void SpawnEnemyWithFactory(string enemyType)
    {
        factory.CreateEnemyByType(enemyType);
    }
}
// ----------- SPAWNER MANAGER

public class EnemyFactory : MonoBehaviour
{
    public GameObject enemyPrefab;
    private EnemyConfig goblinWarrior; // new

    private void Awake()
    {
        goblinWarrior = new EnemyConfig(7, 2f, 2);  // new
    }

    public GameObject CreateEnemyByType(string enemyType)
    {
        if (enemyType == "Warrior") return CreateEnemy(goblinWarrior); // new
        return null;
    }

    private GameObject CreateEnemy(EnemyConfig config)
    {
        GameObject enemy = Instantiate(enemyPrefab, Vector2.zero, Quaternion.identity);
        ConfigureEnemyComponents(enemy, config);
        return enemy;
    }

    private void ConfigureEnemyComponents(GameObject enemy, EnemyConfig config)
    {
        // configure enemy_health, enemy_movement, enemy_combat stats
    }
}
