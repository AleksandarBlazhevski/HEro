using Unity.VisualScripting;
using UnityEngine;

public class SpriteRotator : MonoBehaviour
{
    [SerializeField] float offset = -90;
    [SerializeField] float angularSpeed = 180;
    [SerializeField] Transform target;

    float initialSpeed;

    void Start()
    {
        initialSpeed = angularSpeed;
    }

    void FixedUpdate()
    {
        if (target != null) {
            Vector2 direction = target.position - transform.position;
        
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + offset;

            Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation , angularSpeed * Time.deltaTime);
        }
    }

    public void setSpeed(float speed)
    {
        this.angularSpeed = speed;
    }

    public void resetSpeed()
    {
        angularSpeed = initialSpeed;
    }

    public void setTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void clearTarget()
    {
        target = null;
    }

    public void snapAtDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + offset;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation , 360); //360 degrees angular speed

    }
}
