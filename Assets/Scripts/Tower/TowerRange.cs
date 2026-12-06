using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.HID;

public class TowerRange : MonoBehaviour
{
    [SerializeField] private Tower towerData;
    public List<EnemyHealth> enemyList = new();

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //ReadValueで値を取り出す
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            if(Physics.Raycast(ray,out RaycastHit hit))
            {
                CheckHit(hit);
            }
        }
    }
    private void CheckHit(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent<TowerRange>(out var towerRange))
        {
            Debug.Log($"{towerRange}をクリックした！");
        }
        else
        {
            Debug.Log($"それ以外をクリックした！");
        }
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
}
