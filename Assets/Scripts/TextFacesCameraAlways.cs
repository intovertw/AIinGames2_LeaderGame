using UnityEngine;

public class TextFacesCameraAlways : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        transform.LookAt(mainCamera.transform.position);
        transform.Rotate(0,180,0);
    }
}
