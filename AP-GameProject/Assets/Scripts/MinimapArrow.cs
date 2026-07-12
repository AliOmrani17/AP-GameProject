using UnityEngine;

public class MinimapArrow : MonoBehaviour
{
    public bool isArrowPointingUp = true;
    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 moveDirection = (currentPosition - lastPosition).normalized;

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

            if (isArrowPointingUp)
            {
                angle -= 90f;
            }

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        lastPosition = currentPosition;
    }
}