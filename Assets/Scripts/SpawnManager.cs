using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject obstaclePrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    private float startDelay = 2.0f;
    private float repeatRate = 2.0f;
    private PlayerController pcs;
    void Start()
    {
        pcs = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {
        //deletespawns();
    }

    void SpawnObstacle()
    {
        if (pcs.GameOver == false)
        {
            Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        }
    }
    
   /* void deletespawns()
    {
        if (obstaclePrefab.transform.position.x < -9)
        {
            Destroy(obstaclePrefab);
        }
    }

    */ 

    //yukarda yapmak istediğimizi Moveleft.cs içinde yaptık.
}
