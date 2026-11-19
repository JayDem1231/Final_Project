using UnityEngine;

public class CameraControls : MonoBehaviour
{

    public float rotationX = 0f; 
    public float rotationY = 0f;

    public float sensitivity = 15f;
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.5f, -5f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;
        Vector3 desiredpoint = target.position + (target.rotation * offset);

        rotationX += Input.GetAxis("Mouse Y") * -1 * sensitivity;
        rotationY += Input.GetAxis("Mouse X") * sensitivity;
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);

        transform.position = Vector3.Lerp(transform.position, desiredpoint, 10f * Time.deltaTime);

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
