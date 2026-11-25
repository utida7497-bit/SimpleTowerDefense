using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Data/Enemy")]
public class Enemy : ScriptableObject
{
    public float DropCoins = 10f;
    public float speed = 50f;
    public float HP = 30f;

    public Enemy.EnemyType enemyType;
    public enum EnemyType
    {
        normal = 0,
        speed = 1,
        tank = 2,
        boss = 3,
    }
}
