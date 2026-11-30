using UnityEngine;
using Cysharp.Threading.Tasks;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] EnemyMove enemyPrefab;
    [SerializeField] int spawnCount;
    [SerializeField] int spawnDelay;

    [SerializeField,Tooltip("敵の向かう目的地(target)")] Transform mainCore;
    void Start()
    {
        Spawn().Forget();
    }
    private async UniTask Spawn()
    {
        while (spawnCount > 0)
        {
            var enemy = Instantiate(enemyPrefab,transform.position, Quaternion.identity);
            enemy.InitEnemy(mainCore);
            spawnCount--;
            await UniTask.Delay(spawnDelay * 1000);
        }
    }
}
