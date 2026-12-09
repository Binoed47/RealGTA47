using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text levelText;

    [SerializeField] private string enemyName = "Unit";
    [SerializeField] private int health = 100;
    [SerializeField] private int level = 1;

    private string startName;
    private int startHealth;
    private int startLevel;

    public string EnemyName
    {
        get => enemyName;
        set
        {
            enemyName = value;
            UpdateUI();
        }
    }

    public int Health
    {
        get => health;
        set
        {
            health = value;
            UpdateUI();
        }
    }

    public int Level
    {
        get => level;
        set
        {
            level = value;
            UpdateUI();
        }
    }

    private void Awake()
    {
        ReadFromUI();
        startName = enemyName;
        startHealth = health;
        startLevel = level;
        UpdateUI();
    }

    public void ResetStats()
    {
        enemyName = startName;
        health = startHealth;
        level = startLevel;
        UpdateUI();
    }

    private void ReadFromUI()
    {
        if (nameText != null && !string.IsNullOrWhiteSpace(nameText.text))
            enemyName = nameText.text;

        if (healthText != null && int.TryParse(healthText.text, out int parsedHealth))
            health = parsedHealth;

        if (levelText != null && int.TryParse(levelText.text, out int parsedLevel))
            level = parsedLevel;
    }

    private void UpdateUI()
    {
        if (nameText != null)
            nameText.text = enemyName;

        if (healthText != null)
            healthText.text = health.ToString();

        if (levelText != null)
            levelText.text = level.ToString();
    }
}
