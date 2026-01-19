using System.Collections.Generic;
using UnityEngine;

/// Central manager that coordinates both spawning approaches.
public class EnemySpawnManager : MonoBehaviour
{
    [Header("Spawner References")]
    public EnemyFactory factory;
    public TelescopingEnemySpawner telescopingSpawner;

    // FACTORY PATTERN METHODS - Clean and Scalable
    /// Spawns enemies using the Factory pattern by enemy type name
    /// Notice: We just delegate to the factory - it handles everything

    public void SpawnEnemyWithFactory(string enemyType, int count = 1)
    {
        if (factory == null)
        {
            Debug.LogError("Factory reference not set!");
            return;
        }

        factory.CreateEnemiesByType(enemyType, count);
    }


    /// Spawns a random enemy using the Factory pattern

    public void SpawnRandomEnemyWithFactory(int count = 1)
    {
        if (factory == null)
        {
            Debug.LogError("Factory reference not set!");
            return;
        }

        factory.CreateRandomEnemies(count);
    }

    // TELESCOPING PATTERN METHODS - Rigid and Hard to Maintain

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


    /// Gets all available enemy type names from the factory

    public List<string> GetAllEnemyTypes()
    {
        if (factory != null)
        {
            return factory.GetAllEnemyTypes();
        }
        return new List<string>();
    }


    /// Kills all enemies in the scene

    public void KillAllEnemies()
    {
        Enemy_Health[] allEnemies = FindObjectsByType<Enemy_Health>(FindObjectsSortMode.None);
        foreach (Enemy_Health enemy in allEnemies)
        {
            Destroy(enemy.gameObject);
        }
        Debug.Log($"Destroyed {allEnemies.Length} enemies");
    }


    /// Freezes/unfreezes all enemies

    public void ToggleFreezeEnemies(bool freeze)
    {
        Enemy_Movement[] allEnemies = FindObjectsByType<Enemy_Movement>(FindObjectsSortMode.None);
        foreach (Enemy_Movement enemy in allEnemies)
        {
            enemy.enabled = !freeze;

            // Also stop their rigidbody
            Rigidbody2D rb = enemy.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                if (freeze)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.simulated = false;
                }
                else
                {
                    rb.simulated = true;
                }
            }
        }
        Debug.Log($"Enemies {(freeze ? "frozen" : "unfrozen")}");
    }

    /// Counts current enemies in scene
    public int GetEnemyCount()
    {
        return FindObjectsByType<Enemy_Health>(FindObjectsSortMode.None).Length;
    }
}