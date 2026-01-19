using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statsSlots;
    public CanvasGroup statsCanvas;
    private bool statsOpen = false;


    private void Start()
    {
        UpdateAllStats();
    }

    private void Update()
    {
        if (Input.GetButtonDown("ToggleStats"))
        {
            if (statsOpen)
            {
                statsCanvas.alpha = 0;
                statsOpen = false;
                UpdateAllStats();
                Time.timeScale = 1; // resumes time in game
            }
            else if (!statsOpen)
            {
                Time.timeScale = 0; // pauses time in game
                UpdateAllStats();
                statsCanvas.alpha = 1;
                statsOpen = true;

            }

        }
    }

    public void UpdateDamage()
    {
        statsSlots[0].GetComponentInChildren<TMP_Text>().text = "Damage: " + StatsManager.Instance.damage;
    }

    public void UpdateSpeed()
    {
        statsSlots[1].GetComponentInChildren<TMP_Text>().text = "Speed: " + StatsManager.Instance.speed;
    }

    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
    }

    // public void UpdateStrength(){}
    // public void UpdateAgility(){}
    // public void UpdateIntelligence(){}
}
