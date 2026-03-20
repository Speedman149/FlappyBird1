using UnityEngine;

public class ColiderScript : MonoBehaviour
{
    public LogicScript logic;
    public bool isColided = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isColided)
        {
            logic.AddScore();
            isColided = true;
        }
    }
}
