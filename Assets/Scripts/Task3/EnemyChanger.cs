using TMPro;
using UnityEngine;

public class EnemyChanger : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    private Enemy[] enemies;

    private void Start()
    {
        enemies = FindObjectsByType<Enemy>();
    }

    public void FilterByHealth()
    {
        if (!int.TryParse(inputField.text, out int minHealth))
            return;

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.Health > minHealth);
        }
    }

    public void FilterByLevel()
    {
        if (!int.TryParse(inputField.text, out int targetLevel))
            return;

        foreach (Enemy enemy in enemies)
        {
            enemy.gameObject.SetActive(enemy.Level == targetLevel);
        }
    }

    public void ResetAll()
    {
        foreach (Enemy enemy in enemies)
        {
            enemy.ResetStats();
            enemy.gameObject.SetActive(true);
        }
    }

    public void MakeBoss()
    {
        string targetName = inputField.text.Trim();
        if (string.IsNullOrEmpty(targetName))
            return;

        foreach (Enemy enemy in enemies)
        {
            if (enemy.EnemyName == targetName)
            {
                enemy.EnemyName = "Boss";
                enemy.Level += 1;
                enemy.Health *= 3;
            }
        }
    }
}
