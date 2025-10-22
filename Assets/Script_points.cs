using UnityEngine;

public class Script_points : MonoBehaviour
{
    public LogicScript logic;
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        // You can add per-frame logic here later
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        logic.addScore();
        GameObject.Destroy(gameObject);
    }

}
