using System.Threading;
using UnityEngine;

public class PipeSpawn : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 3;
    private float timer = 0;
    public float highestOffetset = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pipeSpawner();
        
    }

    // Update is called once per frame
    void Update()
    {  
        if (timer < spawnRate)
        {
            timer+= Time.deltaTime;
        }else
        {
            pipeSpawner();
            timer = 0;
        }
        
    }
    void pipeSpawner()
    {
        float lowestPoint = transform.position.y - highestOffetset;
        float highestPoint = transform.position.y + highestOffetset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
