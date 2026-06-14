using System;
using UnityEngine;
using UnityEngine.AI;

public class LeaderBehavior : MonoBehaviour
{
    public float m_RandomWalkRange = 25.0f;
    NavMeshAgent m_Agent;

    [SerializeField] private float sightDistance;

    [SerializeField] private EnemyLeaderStates currentState;

    private LayerMask enemyLayers, capturedCivLayer, leaderLayer;
    private GameObject currentTarget;
    //private bool hasManyTargets;

    public int civilianCount;

    private enum EnemyLeaderStates
    {
        Wandering,
        Chase,
        Flee
    }

    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();

        enemyLayers = LayerMask.GetMask("Civilian", "Leader");
        capturedCivLayer = LayerMask.NameToLayer("CapturedCivilian");
        leaderLayer = LayerMask.NameToLayer("Leader");

        //hasManyTargets = false;
    }

    void Update()
    {
        //if(currentTarget != null) Debug.Log($"{gameObject.name}: Target:{currentTarget.name}");

        civilianCount = GetComponent<CaptureHandler>().civilianCount;

        switch (currentState)
        {
            case EnemyLeaderStates.Wandering:
                UpdateWander();
                break;
            case EnemyLeaderStates.Chase:
                UpdateChase();
                break;
            case EnemyLeaderStates.Flee:
                UpdateFlee();
                break;
        }
    }
   
    void ChangeState(EnemyLeaderStates newState)
    {
        if (currentState == newState)
        {
            return;
        }

        currentState = newState;
    }

    void UpdateWander()
    {
        if (!DetectTarget())
        {
            if (m_Agent.pathPending || !m_Agent.isOnNavMesh || m_Agent.remainingDistance > 0.1f)
                return;

            m_Agent.SetDestination(m_RandomWalkRange * UnityEngine.Random.insideUnitSphere);
        }
        else
        {
            m_Agent.ResetPath();
        }
    }

    void UpdateChase()
    {
        float distanceToTarget = Vector3.Distance(transform.position, currentTarget.transform.position);

        if(distanceToTarget >= sightDistance || !currentTarget.activeSelf || currentTarget.layer == capturedCivLayer)
        {
            m_Agent.ResetPath();
            ChangeState(EnemyLeaderStates.Wandering);
        }
        else if (currentTarget.layer == leaderLayer && currentTarget.GetComponent<CaptureHandler>().civilianCount > civilianCount)
        {
            m_Agent.ResetPath();
            ChangeState(EnemyLeaderStates.Flee);
        }
        else
        {
            m_Agent.SetDestination(currentTarget.transform.position);
        }
    }

    void UpdateFlee()
    {
        Debug.Log($"{gameObject.name}: Ahh Leader with many!!! get out!");

        float distanceToTarget = Vector3.Distance(transform.position, currentTarget.transform.position);

        Vector3 targetDirection = currentTarget.transform.position - transform.position;

        if(distanceToTarget > sightDistance)
        {
            m_Agent.ResetPath();
            ChangeState(EnemyLeaderStates.Wandering);
        }

        m_Agent.SetDestination(-targetDirection);
    }

    bool DetectTarget()
    {
        int index = 0;
        Collider[] hits;
        hits = Physics.OverlapSphere(transform.position, sightDistance, enemyLayers);

        if (hits.Length > 1)
        {
            if (hits[index].gameObject == gameObject || !hits[index].gameObject.activeSelf)
            {
                index++;
            }

            currentTarget = hits[index].gameObject;

            if (currentTarget.layer == leaderLayer && currentTarget.GetComponent<CaptureHandler>().civilianCount >= civilianCount)
            {
                ChangeState(EnemyLeaderStates.Flee);
            }
            else
            {
                ChangeState(EnemyLeaderStates.Chase);
            }

            return true;
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightDistance);
    }
}