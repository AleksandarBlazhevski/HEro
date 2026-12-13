using UnityEngine;

public class Explosive : MonoBehaviour
{

    [SerializeField] GameObject spawnProjectilesPrefab;
    [SerializeField] uint totalNumProjectiles;
    [SerializeField] ExplosionType type = ExplosionType.NONE;
    [SerializeField] bool shouldPersists = false;
    [SerializeField] float explodeTime = 4f;

    [SerializeField] float timer;
    [SerializeField] bool exploded = false;

    void Start()
    {
        timer = 0f;
    }


    void FixedUpdate()
    {
        tick();
    }

    private void tick()
    {
        if(!exploded && timer >= explodeTime)
        {
            explode();
        }

        timer += Time.deltaTime;
    }

    private void explode()
    {
        switch (type)
        {
            case ExplosionType.SPHERE:
                spawnSphereProjectiles();
                break;
        }

        exploded = true;
        if (!shouldPersists)
        {
            Destroy(gameObject);
        }

    }

    private void spawnSphereProjectiles()
    {
        float currAngle = 0f;
        float deltaAngle = 360f / totalNumProjectiles;
        for(int i = 0; i < totalNumProjectiles; i++)
        {
            Instantiate(spawnProjectilesPrefab, transform.position, Quaternion.Euler(0f, 0f, currAngle));
            currAngle += deltaAngle;
        }
    }
}

enum ExplosionType
{
    NONE,
    SPHERE,
    
}
