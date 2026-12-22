using TMPro;
using UnityEngine;

public class EnemyCountDisplayer : MonoBehaviour
{
    [SerializeField] private LevelEnemySpawnDirector enemySpawnDirector;
    [SerializeField] private TextMeshProUGUI displayText;

    private void Update()
    {
        displayText.SetText(enemySpawnDirector.CurrentSpawned.ToString());
    }
}