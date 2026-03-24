using UnityEngine;

public class PipeScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float ColumnSpeed = 5;
    public float DeadZone = -20;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + Vector3.left * ColumnSpeed * Time.deltaTime;
        if(transform.position.x < DeadZone)
        {
            Destroy(gameObject);
        }
    }
}
