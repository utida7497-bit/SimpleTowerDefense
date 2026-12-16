using UnityEngine;

[CreateAssetMenu(fileName = "Tower", menuName = "Data/Tower")]
public class Tower : ScriptableObject
{
    public float power;
    public float attackRadius = 1.5f;
    public float attackCooldown = 3f;
    public GameObject towerGhost;
    public GameObject towerPrefab;

    public Tower.TowerType towerType;
    public enum TowerType
    {
        normal = 0,
        fire = 1,
        freeze = 2,
        laser = 3,
    }
}
