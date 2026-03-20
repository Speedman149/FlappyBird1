using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public float spwanRate = 2;
    private float time = 0;
    public float heightOffset = 10;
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
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint,highestPoint),0), transform.rotation);
    }
}
