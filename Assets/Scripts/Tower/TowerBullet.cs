using UnityEngine;
public class TowerBullet : MonoBehaviour
{
    [SerializeField] private float speed;

    private EnemyHealth target;
    private float power;

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position,target.transform.position,speed*Time.deltaTime);

        if (Vector3.Distance(transform.position,target.transform.position) < 0.3f)
        {
            target.TakeDamage(power);
            Destroy(gameObject);
        }
    }

    /// <summary> 敵情報と攻撃力を受け取って読みこむ </summary>
    /// <param name="target"> 敵の情報(ターゲット) </param>
    /// <param name="power"> 攻撃力(弾の威力) </param>
    public void InitBullet(EnemyHealth target,float power)
    {
        this.target = target;
        this.power = power;
    }
}
