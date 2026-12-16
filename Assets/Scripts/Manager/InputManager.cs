using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private Tower towerData;

    private TowerRange selectedRange;
    private GameObject ghost; 

    private void Awake()
    {
        ghost = Instantiate(towerData.towerGhost);
        ghost.SetActive(false); 
    }

    private void Update()
    {
        //ReadValueで値を取り出す
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        bool isHit = Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore);

        if (isHit) CheckHover(hit); //当たっている間true
        else HideCandidate();

        if (Mouse.current.leftButton.wasPressedThisFrame && isHit) //当たった瞬間
        {
            CheckHit(hit);
        }
    }

    /// <summary> クリックしたオブジェクトが何か確認する </summary>
    /// <param name="hit">rayを飛ばして当たったオブジェクト</param>
    private void CheckHit(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent<StageGlid>(out var stageGlid)
            && stageGlid.TryGetCell(hit.point, out var cell)
            && !stageGlid.IsOccupied(cell))
        {
            stageGlid.Occupy(cell);
            Instantiate(towerData.towerPrefab,stageGlid.GetCellCenter(cell),Quaternion.identity);
            HideCandidate();
            return;
        }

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

    /// <summary> マウスが当たっているオブジェクトが何か確認する </summary>
    private void CheckHover(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent<StageGlid>(out var stageGlid) 
            && stageGlid.TryGetCell(hit.point, out var cell)
            && !stageGlid.IsOccupied(cell))
        {
            ghost.transform.position = stageGlid.GetCellCenter(cell);
            ghost.SetActive(true);
        }
        else
        {
            HideCandidate();
        }
    }

    /// <summary> 候補の非表示 </summary>
    private void HideCandidate()
    {
        ghost.SetActive(false);
    }

    /// <summary> 塔の攻撃範囲の表示非表示 </summary>
    private void SelectTower(TowerRange tower)
    {
        if (selectedRange != null) selectedRange.SetCircleVisible(false);
        selectedRange = tower;
        if (selectedRange != null) selectedRange.SetCircleVisible(true);
    }
    
}
