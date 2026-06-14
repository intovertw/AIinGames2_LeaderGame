using TMPro;
using UnityEngine;

public class CaptureHandler : MonoBehaviour
{
    private GameObject currentTarget;

    private LayerMask civilianLayer, leaderLayer, capturedCivLayer, enemyLayers;

    public int civilianCount;

    [SerializeField] private float captureDistance;
    [SerializeField] private TMP_Text countText;

    void Start()
    {
        enemyLayers = LayerMask.GetMask("Civilian", "Leader");

        civilianLayer = LayerMask.NameToLayer("Civilian");
        leaderLayer = LayerMask.NameToLayer("Leader");
        capturedCivLayer = LayerMask.NameToLayer("CapturedCivilian");

        civilianCount = 0;
    }

    void Update()
    {
        DetectTarget();

        countText.text = civilianCount.ToString();
    }

    void DetectTarget()
    {
        int index = 0;
        Collider[] hits;
        hits = Physics.OverlapSphere(transform.position, captureDistance, enemyLayers);

        if (hits.Length > 1)
        {
            if (hits[index].gameObject == gameObject)
            {
                index++;
            }

            currentTarget = hits[index].gameObject;

            //Debug.Log($"{gameObject.name}: Capture target: {currentTarget.name}");

            if (currentTarget.layer == civilianLayer)
            {
                //Debug.Log($"{gameObject.name}: Captured Civilian: {currentTarget.name}");

                CaptureCivilian();
            }
            else if (currentTarget.layer == leaderLayer)
            {
                Debug.Log($"{gameObject.name}: Captured Leader: {currentTarget.name}");

                CaptureLeader();
            }
        }
    }

    void CaptureCivilian()
    {
        currentTarget.layer = capturedCivLayer;

        currentTarget.GetComponent<Renderer>().material = gameObject.GetComponent<Renderer>().material;

        civilianCount++;

        currentTarget.GetComponent<CitizenBehavior>().SetCapturedBehavior(gameObject);
    }

    void CaptureLeader()
    {
        if(civilianCount > currentTarget.GetComponent<CaptureHandler>().civilianCount)
        {
            currentTarget.SetActive(false);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.darkViolet;

        Gizmos.DrawWireSphere(transform.position, captureDistance);
    }
}
