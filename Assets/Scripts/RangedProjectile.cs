using UnityEngine;

public class RangedProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private bool isBlokedByWalls = false;
    [SerializeField] private bool shouldPersist = true;
    [SerializeField] private string target = "Player";
    [SerializeField] GameObject impactPariclePrefab;
    [SerializeField] AudioSource audioSource;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        rb.AddForce(transform.up * speed, ForceMode2D.Impulse);
    }

    public void SetDamage(float newDamage)
    {
        if(newDamage <= 0)
        {
            Debug.Log("Projectile damage can not be 0 or negative");
            return;
        }
        damage = newDamage;
    }

    public void SetSpeed(float newSpeed)
    {
        if(newSpeed <= 0)
        {
            Debug.Log("Projectile speed can not be 0 or negative");
            return;
        }
        speed = newSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Collapsable"))
        {
            Debug.Log($"Trigger on {collision.gameObject.name}");
            collision.GetComponent<Shield>().takeDamage(damage);
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag(target))
        {
            Unit unit = collision.gameObject.GetComponent<Unit>();

            if(unit != null)
            {
                Vector2 direction = (collision.transform.position - transform.position).normalized;
                unit.Stagger(direction, damage / 10f); //todo constants
                unit.TakeDamage(damage);
            }else
            {
                HealthbarManager healthbar = collision.gameObject.GetComponentInChildren<HealthbarManager>();
                if(healthbar != null)
                {
                    // Debug.Log($"Health manager detected. {collision.gameObject.name} took: {damage} points of damage");
                    healthbar.takeDamage(damage);
                }
            }



            Destroy(gameObject);
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("wall") && isBlokedByWalls)
        {
            rb.linearVelocity = Vector2.zero;

            if (audioSource)
            {
                audioSource.Play();
            }
            
            if(impactPariclePrefab != null)
            {
                ColliderDistance2D contact = collision.Distance(GetComponent<Collider2D>());
                Vector2 spawnPos = collision.transform.position;

                Quaternion spawnRotation = Quaternion.FromToRotation(Vector3.up, contact.normal);

                GameObject particles = Instantiate(impactPariclePrefab, spawnPos, spawnRotation);
                Destroy(particles, 2f);
            }

            GetComponent<Collider2D>().enabled = false;

            if (!shouldPersist)
            {
                Destroy(gameObject);
            }
        }
   
    }
}