using Unity.Mathematics;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform ToFollow;

    public bool3 Restrict;

    private Vector3 offset;

    private void Awake()
    {
        if (ToFollow == null)
        {
            Destroy(this);
            return;
        }

        offset = transform.position - ToFollow.position;
    }

    private void Update()
    {
        if (ToFollow == null)
        {
            Destroy(this);
            return;
        }

        Vector3 position = new();

        if (!Restrict.x)
        {
            position.x = ToFollow.position.x;
        }
        if (!Restrict.y)
        {
            position.y = ToFollow.position.y;
        }
        if (!Restrict.z)
        {
            position.z = ToFollow.position.z;
        }

        transform.position = position + offset;
    }
}
