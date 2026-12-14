using UnityEngine;

public class CameraLockY : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float xOffset = 2f;
    [SerializeField] private bool useInitialY = true;
    [SerializeField] private float lockedY = 0f;

    private float fixedY;
    private float fixedZ;

    private void Awake()
    {
        fixedY = useInitialY ? transform.position.y : lockedY;
        fixedZ = transform.position.z;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        float followX = target.position.x + xOffset;
        transform.position = new Vector3(followX, fixedY, fixedZ);
    }
}
