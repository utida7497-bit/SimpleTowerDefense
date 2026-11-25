using UnityEngine;
using Cysharp.Threading.Tasks;

public class TowerAttack : MonoBehaviour
{
    [SerializeField] private Tower towerData;
    [SerializeField] private TowerBullet bulletPrefab;

    TowerRange towerRange;

    private void Awake()
    {
        towerRange = GetComponentInChildren<TowerRange>();        
    }

    private void Start()
    {
        Attack().Forget();
    }

    /// <summary> 攻撃範囲内の敵をクールタイムごとに攻撃する </summary>
    private async UniTask Attack()
    {
        while (true) {
            await UniTask.WaitUntil(() => towerRange.enemyList.Count > 0);

            //listを全てnullCheckする(true(null)なら削除)
            towerRange.enemyList.RemoveAll(enemy => enemy == null);

            if(towerRange.enemyList.Count <= 0)continue;

            Debug.Log(towerRange.enemyList[0]+"を攻撃！");
            var bullet = Instantiate(bulletPrefab,transform.position, Quaternion.identity);
            bullet.InitBullet(towerRange.enemyList[0], towerData.power);

            await UniTask.Delay(3000);
        }
    }
}
