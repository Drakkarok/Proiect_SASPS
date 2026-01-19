using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthTextAnimator;
    public DebugUI debugUI; // Reference to debug UI for god mode check

    private void Start()
    {
        healthText.text = "HP " + StatsManager.Instance.currentHealth + "/" + StatsManager.Instance.maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        // GOD mode check
        if (debugUI != null && debugUI.IsGodModeActive() && amount < 0)
        {
            Debug.Log("God Mode: Damage ignored!");
            return;
        }

        StatsManager.Instance.currentHealth += amount;
        healthTextAnimator.Play("hp-text-update");
        healthText.text = "HP " + StatsManager.Instance.currentHealth + "/" + StatsManager.Instance.maxHealth;

        if (StatsManager.Instance.currentHealth < 0)
        {
            gameObject.SetActive(false);
        }
    }
}