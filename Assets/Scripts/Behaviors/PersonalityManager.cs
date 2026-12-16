using UnityEngine;

public enum EnemyPersonality
{
    Aggresive,
    Tactical,
    Patrol,
    Cowardly,
    //Brave_idiot
}

public class PersonalityManager : MonoBehaviour
{
    public EnemyPersonality CurrentPersonality { get; private set;  }

    private void Awake()
    {
        AssignRandomPersonality();
    }

    private void AssignRandomPersonality ()
    {
        EnemyPersonality[] personalities =
        {
            EnemyPersonality.Aggresive,
            EnemyPersonality.Tactical,
            EnemyPersonality.Patrol,
            EnemyPersonality.Cowardly,
           // EnemyPersonality.Brave_idiot
        };
    CurrentPersonality =
            personalities[Random.Range(0, personalities.Length)];

        Debug.Log($"{gameObject.name} personality: {CurrentPersonality}");
    }
}