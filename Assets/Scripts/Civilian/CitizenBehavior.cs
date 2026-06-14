using UnityEngine;
using UnityEngine.AI;

public class CitizenBehavior : MonoBehaviour
{
    public float m_Range = 25.0f;
    NavMeshAgent m_Agent;

    private bool isCaptured;
    private GameObject currentLeader;

    private Material defaultMaterial;
    private LayerMask civilianLayer;

    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();

        defaultMaterial = GetComponent<Renderer>().material;

        isCaptured = false;

        civilianLayer = LayerMask.NameToLayer("Civilian");
    }

    void Update()
    {
        if (!isCaptured) RandomWalk();
        else
        {
            m_Agent.SetDestination(currentLeader.transform.position);
            
            if (!currentLeader.activeSelf)
            {
                ResetBehavior();
            }
        }
    }

    void RandomWalk()
    {
        if (m_Agent.pathPending || !m_Agent.isOnNavMesh || m_Agent.remainingDistance > 0.1f)
            return;

        m_Agent.destination = m_Range * Random.insideUnitSphere;
    }

    public void SetCapturedBehavior(GameObject leader)
    {
        isCaptured = true;

        currentLeader = leader;

        m_Agent.stoppingDistance = 20;
    }

    void ResetBehavior()
    {
        isCaptured = false;

        m_Agent.ResetPath();

        gameObject.GetComponent<Renderer>().material = defaultMaterial;
        gameObject.layer = civilianLayer;

        m_Agent.stoppingDistance = 0;
    }
}