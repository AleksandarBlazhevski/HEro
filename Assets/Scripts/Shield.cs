using UnityEngine;

public class Shield : MonoBehaviour
{
    [SerializeField] float totalLife = 100;
    [SerializeField] float currentLife;

    void Start()
    {
        currentLife = totalLife;
    }

    public void takeDamage(float value)
    {
        if(value < 0) return;

        currentLife -= value;

        if(currentLife < 0)
        {
            Destroy(this);
        }
    }

}
