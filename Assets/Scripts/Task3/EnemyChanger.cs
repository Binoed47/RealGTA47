using TMPro;
using UnityEngine;

public class EnemyChanger : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    private Enemy[] enemies;

    private void Start()
    {
        EnsureEnemies();
    }

    private void EnsureEnemies()
    {
        if (enemies == null || enemies.Length == 0)
        {
            enemies = FindObjectsByType<Enemy>();
        }
    }

    public void FilterByHealth()
    {
        EnsureEnemies();
        if (!int.TryParse(inputField.text, out int minHealth))
            return;

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.Health > minHealth);
        }
    }

    public void FilterByLevel()
    {
        EnsureEnemies();
        if (!int.TryParse(inputField.text, out int targetLevel))
            return;

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.Level == targetLevel);
        }
    }

    public void ResetAll()
    {
        EnsureEnemies();
        foreach (Enemy enemy in enemies)
        {
            enemy.ResetStats();
            enemy.gameObject.SetActive(true);
        }
    }

    public void MakeBoss()
    {
        EnsureEnemies();
        string targetName = inputField.text.Trim();
        if (string.IsNullOrEmpty(targetName))
            return;

        foreach (Enemy enemy in enemies)
        {
            if (string.Equals(enemy.EnemyName?.Trim(), targetName, System.StringComparison.OrdinalIgnoreCase))
            {
                enemy.EnemyName = "Boss";
                enemy.Level += 1;
                enemy.Health *= 3;
            }
        }
    }
}
