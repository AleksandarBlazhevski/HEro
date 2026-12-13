using UnityEngine;

public class ExpirationTime : MonoBehaviour
{
    [SerializeField] private float timeToLive = 1f;

    void Update()
    {
        timeToLive -= Time.deltaTime;

        if (timeToLive <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void setTimeToLive(float value)
    {
        if(value < 0) return;
        timeToLive = value;
    }
}
