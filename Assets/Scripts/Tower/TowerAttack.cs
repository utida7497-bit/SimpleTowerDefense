using UnityEngine;
using Cysharp.Threading.Tasks;

public class TowerAttack : MonoBehaviour
{
    [SerializeField] private Tower data;

    TowerRange towerRange;

    private void Awake()
    {
        towerRange = GetComponentInChildren<TowerRange>();        
    }

    private void Start()
    {
        Attack().Forget();
    }

    private async UniTask Attack()
    {
        while (true) {
            await UniTask.WaitUntil(() => towerRange.enemyList.Count > 0);

            //listを全てnullCheckする(true(null)なら削除)
            towerRange.enemyList.RemoveAll(enemy => enemy == null);

            if(towerRange.enemyList.Count <= 0)continue;

            Debug.Log(towerRange.enemyList[0]+"を攻撃！");
            towerRange.enemyList[0].TakeDamage(data.power);

            await UniTask.Delay(3000);
        }
    }
}
