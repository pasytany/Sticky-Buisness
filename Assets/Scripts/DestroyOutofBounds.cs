using UnityEngine;

public class DestroyOutofBounds : MonoBehaviour
{
    private float outOfBounce = -15.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < outOfBounce)
        {
            Destroy(gameObject);
        }
    }
}
