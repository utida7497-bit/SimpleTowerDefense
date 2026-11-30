using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] private Enemy enemyData;
    [SerializeField] Transform target;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = enemyData.speed;
    }
    void Start()
    {      
      agent.SetDestination(target.transform.position);
    }
    public void InitEnemy(Transform goal)
    {
        this.target = goal;
    }
}
