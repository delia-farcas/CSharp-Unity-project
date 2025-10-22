using UnityEngine;

public class spawnersScript : MonoBehaviour
{
    public GameObject spawner_1;
    public GameObject spawner_2;
    public GameObject spawner_3;
    public GameObject spawner_4;
    private float timer = 0;
    public float spawnRate = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveObjects(1);
    }

    // Update is called once per frame
    void Update()
    {   if(timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            int value = UnityEngine.Random.Range(1, 5);
            MoveObjects(value);
            timer = 0;
        }
        
            
    }

    void MoveObjects(int x)
    {
        if (x == 1)
        {
            Instantiate(spawner_1, transform.position, transform.rotation);
        }
        else if (x == 2)
        {
            Instantiate(spawner_2, transform.position, transform.rotation);
        }
        else if (x == 3)
        {
            Instantiate(spawner_3, spawner_3.transform.position, transform.rotation);
        }
        else
        {
            Instantiate(spawner_4, spawner_4.transform.position, transform.rotation);
        }
        }
}
