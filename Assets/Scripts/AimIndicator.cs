using UnityEngine;

public class AimIndicator : MonoBehaviour
{
    public Transform indicator;   // Drag your small sphere here
    public Camera playerCamera;   // Drag your main camera here
    public float lift = 0.05f;    // Slightly above the surface

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            indicator.position = hit.point + Vector3.up * lift;
        }
    }
}
