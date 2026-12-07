using System.Collections.Generic;
using UnityEngine;


public class TowerRange : MonoBehaviour
{
    [SerializeField] private Tower towerData;
    public List<EnemyHealth> enemyList = new();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (!other.TryGetComponent<EnemyHealth>(out var health)) return;
            Debug.Log(other.gameObject + "が当たった！");
            if (!enemyList.Contains(health)) 
            {
                enemyList.Add(health);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<EnemyHealth>(out var health)) return;
        enemyList.Remove(health);
    }

    /// <summary> 範囲円のデバッグ用 </summary>
    private void OnDrawGizmos()
    {
        Vector3 gizmoPosition = transform.position;
        gizmoPosition.y = 1f;
        UnityEditor.Handles.color = Color.red;
        UnityEditor.Handles.DrawWireDisc(gizmoPosition, Vector3.up, towerData.attackRadius);
    }
}
