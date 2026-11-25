using UnityEngine;
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private Enemy enemyData;
    private float nowHP;
    private bool isDead = false;

    private void Awake()
    {
        nowHP = enemyData.HP;
    }

    /// <summary> その敵が攻撃を受けたときの処理 </summary>
    /// <param name="damage"> 受けるダメージ </param>
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        nowHP -= damage;
        Debug.Log(gameObject + "残りＨＰ："+ nowHP);
        if (nowHP <= 0) Die();
    }

    /// <summary> その敵が倒されたときの処理 </summary>
    private void Die()
    {
        isDead = true;
        Destroy(gameObject);
    }
}
