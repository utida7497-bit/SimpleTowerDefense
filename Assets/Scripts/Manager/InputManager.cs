using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private TowerRange selectedRange;
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //ReadValueで値を取り出す
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit,Mathf.Infinity,~0,QueryTriggerInteraction.Ignore))
            {
                CheckHit(hit);
            }
        }
    }

    /// <summary> rayが当たったオブジェクトが何か確認する </summary>
    /// <param name="hit">rayを飛ばして当たったオブジェクト</param>
    private void CheckHit(RaycastHit hit)
    {
        var towerRange = hit.collider.GetComponentInChildren<TowerRange>();
        if (towerRange != null)
        {
            Debug.Log($"{towerRange}をクリックした！");
            SelectTower(towerRange);
            
        }
        else
        {
            Debug.Log($"それ以外をクリックした！");
            SelectTower(null);
        }
    }
    public void SelectTower(TowerRange tower)
    {
        if (selectedRange != null) selectedRange.SetCircleVisible(false);
        selectedRange = tower;
        if (selectedRange != null) selectedRange.SetCircleVisible(true);
    }
}
