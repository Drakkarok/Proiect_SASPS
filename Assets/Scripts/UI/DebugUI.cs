using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Debug UI for testing and comparing Factory vs Telescoping patterns.
/// Provides controls for spawning enemies, god mode, freezing enemies, etc.
/// </summary>
public class DebugUI : MonoBehaviour
{
    [Header("References")]
    public EnemySpawnManager spawnManager;
    public PlayerHealth playerHealth;

    [Header("UI Elements")]
    public GameObject debugPanel;
    public TMP_Text enemyCountText;
    public TMP_Text godModeText;
    public TMP_Text freezeText;

    [Header("Dropdowns")]
    public TMP_Dropdown factoryEnemyTypeDropdown;
    public TMP_Dropdown telescopingEnemyTypeDropdown;

    private bool godModeActive = false;
    private bool enemiesFrozen = false;
    private bool debugPanelOpen = false;

    private void Start()
    {
        // Initialize dropdowns with enemy types
        InitializeDropdowns();

        // Hide panel by default
        if (debugPanel != null)
        {
            debugPanel.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        // Toggle debug panel with F1
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ToggleDebugPanel();
        }

        // Update enemy count display
        if (debugPanelOpen && enemyCountText != null)
        {
            enemyCountText.text = $"Enemies: {spawnManager.GetEnemyCount()}";
        }
    }

    private void InitializeDropdowns()
    {
        if (spawnManager == null) return;

        var enemyTypes = spawnManager.GetAllEnemyTypes();

        // Initialize Factory dropdown
        if (factoryEnemyTypeDropdown != null)
        {
            factoryEnemyTypeDropdown.ClearOptions();
            factoryEnemyTypeDropdown.AddOptions(enemyTypes);
        }

        // Initialize Telescoping dropdown
        if (telescopingEnemyTypeDropdown != null)
        {
            telescopingEnemyTypeDropdown.ClearOptions();
            telescopingEnemyTypeDropdown.AddOptions(enemyTypes);
        }
    }

    // ===================================================================================
    // UI CONTROL METHODS
    // ===================================================================================

    public void ToggleDebugPanel()
    {
        debugPanelOpen = !debugPanelOpen;
        if (debugPanel != null)
        {
            debugPanel.SetActive(debugPanelOpen);
        }
    }

    private void UpdateUI()
    {
        if (godModeText != null)
        {
            godModeText.text = godModeActive ? "God Mode: ON" : "God Mode: OFF";
            godModeText.color = godModeActive ? Color.green : Color.white;
        }

        if (freezeText != null)
        {
            freezeText.text = enemiesFrozen ? "Enemies: FROZEN" : "Enemies: ACTIVE";
            freezeText.color = enemiesFrozen ? Color.cyan : Color.white;
        }
    }

    // ===================================================================================
    // FACTORY PATTERN SPAWN METHODS
    // ===================================================================================

    public void SpawnFactoryEnemy_1()
    {
        string selectedType = factoryEnemyTypeDropdown.options[factoryEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithFactory(selectedType, 1);
        Debug.Log($"[FACTORY] Spawned 1x {selectedType}");
    }

    public void SpawnFactoryEnemy_5()
    {
        string selectedType = factoryEnemyTypeDropdown.options[factoryEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithFactory(selectedType, 5);
        Debug.Log($"[FACTORY] Spawned 5x {selectedType}");
    }

    public void SpawnFactoryEnemy_10()
    {
        string selectedType = factoryEnemyTypeDropdown.options[factoryEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithFactory(selectedType, 10);
        Debug.Log($"[FACTORY] Spawned 10x {selectedType}");
    }

    public void SpawnFactoryEnemy_20()
    {
        string selectedType = factoryEnemyTypeDropdown.options[factoryEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithFactory(selectedType, 20);
        Debug.Log($"[FACTORY] Spawned 20x {selectedType}");
    }

    public void SpawnFactoryRandomMix()
    {
        // Spawn a mix of random enemies
        for (int i = 0; i < 10; i++)
        {
            spawnManager.SpawnRandomEnemyWithFactory(1);
        }
        Debug.Log("[FACTORY] Spawned 10 random enemies");
    }

    // ===================================================================================
    // TELESCOPING PATTERN SPAWN METHODS
    // ===================================================================================

    public void SpawnTelescopingEnemy_1()
    {
        string selectedType = telescopingEnemyTypeDropdown.options[telescopingEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithTelescoping(selectedType, 1);
        Debug.Log($"[TELESCOPING] Spawned 1x {selectedType}");
    }

    public void SpawnTelescopingEnemy_5()
    {
        string selectedType = telescopingEnemyTypeDropdown.options[telescopingEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithTelescoping(selectedType, 5);
        Debug.Log($"[TELESCOPING] Spawned 5x {selectedType}");
    }

    public void SpawnTelescopingEnemy_10()
    {
        string selectedType = telescopingEnemyTypeDropdown.options[telescopingEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithTelescoping(selectedType, 10);
        Debug.Log($"[TELESCOPING] Spawned 10x {selectedType}");
    }

    public void SpawnTelescopingEnemy_20()
    {
        string selectedType = telescopingEnemyTypeDropdown.options[telescopingEnemyTypeDropdown.value].text;
        spawnManager.SpawnEnemyWithTelescoping(selectedType, 20);
        Debug.Log($"[TELESCOPING] Spawned 20x {selectedType}");
    }

    // ===================================================================================
    // DEBUG CONTROL METHODS
    // ===================================================================================

    /// <summary>
    /// Toggles god mode for the player (invulnerability)
    /// </summary>
    public void ToggleGodMode()
    {
        godModeActive = !godModeActive;

        if (playerHealth != null)
        {
            // Set health to max when activating god mode
            if (godModeActive)
            {
                StatsManager.Instance.currentHealth = StatsManager.Instance.maxHealth;
                playerHealth.healthText.text = "HP " + StatsManager.Instance.currentHealth + "/" + StatsManager.Instance.maxHealth;
            }
        }

        UpdateUI();
        Debug.Log($"God Mode: {(godModeActive ? "ON" : "OFF")}");
    }

    /// <summary>
    /// Toggles freeze state for all enemies
    /// </summary>
    public void ToggleFreezeEnemies()
    {
        enemiesFrozen = !enemiesFrozen;
        spawnManager.ToggleFreezeEnemies(enemiesFrozen);
        UpdateUI();
    }

    /// <summary>
    /// Kills all enemies in the scene
    /// </summary>
    public void KillAllEnemies()
    {
        spawnManager.KillAllEnemies();
        Debug.Log("All enemies destroyed");
    }

    /// <summary>
    /// Check if god mode is active (called by PlayerHealth)
    /// </summary>
    public bool IsGodModeActive()
    {
        return godModeActive;
    }
}