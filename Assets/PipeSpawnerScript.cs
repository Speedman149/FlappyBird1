using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public float spwanRate = 2;
    private float time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawner();
    }

    // Update is called once per frame
    void Update()
    {
        if (time < spwanRate)
        {
            time = time + Time.deltaTime;
        }
        else
        {
            Spawner();
            time = 0;
        }
    }
    void Spawner()
    {
        Instantiate(pipe, transform.position, transform.rotation);
    }
}
