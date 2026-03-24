using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float FlapStrength;
    public LogicScript logic;
    public bool isBirdAlive = true;
    public bool isGameover = false;
    public int offScreenAllowed = 11;
    public InputActionReference jumpAction;
    public Animator BirdFlip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        //the same as draggin but, we already wrote the code so why not
        myRigidBody.linearVelocity = Vector2.up * FlapStrength;
    }

    // Update is called once per frame
    void Update()
    {
        if ((jumpAction.action.WasPressedThisFrame()) && (isBirdAlive == true))
        {
            myRigidBody.linearVelocity = Vector2.up * FlapStrength;
            logic.playJumpSound();
            BirdFlip.SetTrigger("Flap");
        }
        if (transform.position.y > offScreenAllowed || transform.position.y < -offScreenAllowed) 
        {
            if (isGameover == false)
            {
                isGameover = true;

                logic.gameOver();
                isBirdAlive = false;
            }
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        
      
        
            
        logic.gameOver();
        isBirdAlive = false;
        
        logic.playHitSound();
    }
}
