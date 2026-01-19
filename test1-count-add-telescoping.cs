// ----------- SPAWNER MANAGER
public class EnemySpawnManager : MonoBehaviour
{
    public TelescopingEnemySpawner telescopingSpawner;

    public void SpawnEnemyWithTelescoping(string enemyType)
    {
        switch (enemyType)
        {
            case "Warrior": // new
                telescopingSpawner.SpawnGoblinWarrior();
                break;
            default:
                Debug.LogError($"Enemy type '{enemyType}' not recognized!");
                break;
        }
    }
}

public class TelescopingEnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject SpawnGoblinWarrior() //new
    {
        GameObject enemy = Instantiate(enemyPrefab, Vector2.zero, Quaternion.identity);
        ConfigureEnemy(enemy, 7, 2f, 2, 0.8f, 2f, 5f, 1.2f);
        return enemy;
    }
}




