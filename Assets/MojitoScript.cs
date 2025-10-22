using UnityEngine;

public class MojitoScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float jumpSpeed = 10f;
    private bool jumpPressed;
    public LogicScript logic;
    private bool birdActive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) jumpPressed = true; // detect input in Update
    }

    void FixedUpdate()
    {
        if (jumpPressed && birdActive)
        {
            myRigidbody.linearVelocity = Vector2.up * jumpSpeed; // <-- new API
            jumpPressed = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdActive = false; 
    }
}
