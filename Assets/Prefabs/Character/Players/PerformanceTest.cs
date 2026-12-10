using UnityEngine;
using Zeke.TeamSystem;

public class PerformanceTest : MonoBehaviour
{
    [SerializeField] private int iterations = 10;

    private TeamManager teamManager;

    private void Start()
    {
        teamManager = FindAnyObjectByType<TeamManager>();
    }

    private void Update()
    {
        for (int i = 0; i < iterations; i++)
        {
            teamManager.GetClosestEnemy(gameObject);
        }
    }
}