using UnityEngine;
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private Enemy data;
    private float nowHP;
    private bool isDead = false;

    private void Awake()
    {
        nowHP = data.HP;
    }
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        nowHP -= damage;
        Debug.Log(gameObject + "残りＨＰ："+ nowHP);
        if (nowHP <= 0) Die();
    }
    private void Die()
    {
        isDead = true;
        Destroy(gameObject);
    }
}
