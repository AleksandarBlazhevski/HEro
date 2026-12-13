using UnityEngine;

public class ContinuousAttack : MonoBehaviour
{
    [SerializeField] float timeBetweenPulses = 0.25f;
    BasicTimer pulseTimer;
    [SerializeField] float damage = 5f;

    void Start()
    {
        pulseTimer = new BasicTimer();
        pulseTimer.activate();
        //fix off angle spawn
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        transform.localPosition = Vector3.zero;
    }

    void Update()
    {
        pulseTimer.Tick();
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (!pulseTimer.IsFinished(timeBetweenPulses))
        {
            return;
        }

        //Deal damage
        if (collision.gameObject.CompareTag("Player"))
        {
            Unit unit = collision.gameObject.GetComponent<Unit>();

            if(unit != null)
            {
                Vector2 direction = (collision.transform.position - transform.position).normalized;
                unit.Stagger(direction, damage / 10f); //todo constants
                unit.TakeDamage(damage);
            }
        }
        
        //Destory pillars TODO

        pulseTimer.Reset();
        pulseTimer.activate();
    }
}
