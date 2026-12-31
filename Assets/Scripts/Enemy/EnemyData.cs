using UnityEngine;

public class EnemyData
{
    
}

public enum EnemyTypeEnum
{
    Brute = 0,
    Ninja = 1,
    wolf = 2,
    crocodile = 3
}


public static class EnemyTypeExtensions
{
    public static int GetMaxHealth(this EnemyTypeEnum enemyType)
    {
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                return 5; // Brute has more health
            case EnemyTypeEnum.Ninja:
                return 3; // Ninja has less health
            case EnemyTypeEnum.wolf:
                return 4; // Wolf has moderate health
            case EnemyTypeEnum.crocodile:
                return 6; // Crocodile has the most health
            default:
                return 1; // Default health for unknown types
        }
    }

    public static float GetMoveSpeed(this EnemyTypeEnum enemyType)
    {
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                return 2f; // Brute is slower
            case EnemyTypeEnum.Ninja:
                return 4f; // Ninja is faster
            case EnemyTypeEnum.wolf:
                return 3f; // Wolf is moderately fast
            case EnemyTypeEnum.crocodile:
                return 2.5f; // Crocodile is slightly slower than the Ninja
            default:
                return 1f; // Default speed for unknown types
        }
    }

    public static float GetAttackDelay(this EnemyTypeEnum enemyType)
    {
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                return 4f; // Brute has a longer attack delay
            case EnemyTypeEnum.Ninja:
                return 1.2f; // Ninja has a shorter attack delay
            case EnemyTypeEnum.wolf:
                return 2f; // Wolf has a moderate attack delay
            case EnemyTypeEnum.crocodile:
                return 3f; // Crocodile has a longer attack delay
            default:
                return 1f; // Default attack delay for unknown types
        }
    }

    public static float DieAnimationDuration(this EnemyTypeEnum enemyType)
    {
        switch (enemyType)
        {
            case EnemyTypeEnum.Brute:
                return 4.5f; // Duration of the brute's die animation
            case EnemyTypeEnum.Ninja:
                return 4.5f; // Duration of the ninja's die animation
            case EnemyTypeEnum.wolf:
                return 1.2f; // Duration of the wolf's die animation
            case EnemyTypeEnum.crocodile:
                return 1.8f; // Duration of the crocodile's die animation
            default:
                Debug.LogWarning("Unknown enemy type: " + enemyType);
                return 1.0f; // Default duration
        }
    }
}