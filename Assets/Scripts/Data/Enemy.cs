using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Data/Enemy")]
public class Enemy : ScriptableObject
{
    public enum EnemyType
    {
        normal = 0,
        speed = 1,
        tank = 2,
        boss = 3,
    }

    public float HP = 30f;

}
