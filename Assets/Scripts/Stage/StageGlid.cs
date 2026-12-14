using UnityEngine;
public class StageGlid : MonoBehaviour
{
    /// <summary> どのマスを選択しているか知らせる </summary>
    /// <param name="hitPoint">rayが当たったオブジェクトの位置</param>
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
}
