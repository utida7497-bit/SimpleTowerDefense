using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TowerRange : MonoBehaviour
{
    [SerializeField] private Tower towerData;
    public List<EnemyHealth> enemyList = new();
    LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        int segments = 64;
        Vector3[] points = new Vector3[segments];
        for (int i = 0; i < segments; i++)
        {
            float angle = 2f*Mathf.PI*i/segments;
            points[i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * towerData.attackRadius;
            points[i].y = (-transform.position.y + 0.03f) / transform.lossyScale.y;
        }
        Debug.Log(transform.lossyScale.y);
        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);
        SetCircleVisible(false);
    }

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
    public void SetCircleVisible(bool visible)
    {
        lineRenderer.enabled = visible;
    }

}
