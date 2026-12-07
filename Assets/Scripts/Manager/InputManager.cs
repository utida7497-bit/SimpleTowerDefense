using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //ReadValueで値を取り出す
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                CheckHit(hit);
            }
        }
    }

    /// <summary> rayが当たったオブジェクトが何か確認する </summary>
    /// <param name="hit">rayを飛ばして当たったオブジェクト</param>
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
}
