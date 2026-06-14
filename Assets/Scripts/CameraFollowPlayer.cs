using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public GameObject player;
    private float cameraZOffset;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        cameraZOffset = transform.position.z;
    }

    void Update()
    {
        transform.position = new Vector3(player.transform.position.x,
            transform.position.y,
            player.transform.position.z + cameraZOffset);
    }
}