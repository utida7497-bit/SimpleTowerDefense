using System.Collections.Generic;
using UnityEngine;
public class StageGlid : MonoBehaviour
{
    const float topLocalY = 0.5f;

    private HashSet<Vector2Int> occupiedCells = new();

    /// <summary> ray先がどのマスに含まれているか </summary>
    /// <param name="hitPoint">rayが当たった位置</param>
    public bool TryGetCell(Vector3 hitPoint,out Vector2Int cell)
    {
        Vector3 local = transform.InverseTransformPoint(hitPoint);
        int cellnumX = Mathf.RoundToInt(transform.lossyScale.x);    //個数
        int cellnumZ = Mathf.RoundToInt(transform.lossyScale.z);    
        int x = Mathf.FloorToInt((local.x + 0.5f) * cellnumX);
        int y = Mathf.FloorToInt((local.z + 0.5f) * cellnumZ);

        if (x < 0 || x >= cellnumX || y < 0 || y >= cellnumZ)
        {
            cell = default;
            return false;
        }

        cell = new Vector2Int(x, y);
        return true;
    }
    /// <summary> ray先の中心座標を出す </summary>
    /// <param name="cell">rayが当たった位置</</param>
    public Vector3 GetCellCenter(Vector2Int cell)
    {
        int cellnumX = Mathf.RoundToInt(transform.lossyScale.x);    //個数
        int cellnumZ = Mathf.RoundToInt(transform.lossyScale.z);

        float localX =((cell.x + 0.5f) / cellnumX - 0.5f);
        float localZ =((cell.y + 0.5f) / cellnumZ - 0.5f);
        Vector3 localCenter = new(localX, topLocalY, localZ);
        return transform.TransformPoint(localCenter);
    }

    public bool IsOccupied(Vector2Int cell)
    {
        return occupiedCells.Contains(cell);
    }

    public void Occupy(Vector2Int cell)
    {
        occupiedCells.Add(cell);
    }
}
