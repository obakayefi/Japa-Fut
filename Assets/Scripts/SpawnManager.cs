using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    
    public GameObject[] obstaclePrefabs;
    private Vector3 spawnPosition = new Vector3(35, 1, 0);
    private string spawnMethod = "SpawnObstacle";
    private float startDelay = 2f;
    private float repeatRate = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(spawnMethod, startDelay, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObstacle()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            int randomIndex = Random.Range(0, obstaclePrefabs.Length);
            GameObject chosenObstacle = obstaclePrefabs[randomIndex];
            Debug.Log($"obstacle to show {randomIndex}");
            
            var behavior = chosenObstacle.GetComponent<ObstacleBehavior>();
            Vector3 offset = behavior != null ? behavior.spawnOffset : new Vector3(0, Random.Range(-0.2f, 0.3f), 0);;
            
            Vector3 spawnPos = spawnPosition + offset;
            Instantiate(chosenObstacle, spawnPos, chosenObstacle.transform.rotation);
        }
    }
}
