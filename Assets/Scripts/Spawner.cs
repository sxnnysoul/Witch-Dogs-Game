using UnityEngine;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public struct StageWeights
    {
        public float passive;
        public float neutral;
        public float hostile;
    }

    [SerializeField] private GameObject hostile;
    [SerializeField] private GameObject neutral;
    [SerializeField] private GameObject passive;

    [SerializeField] private StageWeights[] stageWeights = new StageWeights[]
    {
        new StageWeights { passive = 100f, neutral = 0f,  hostile = 0f  }, // Stage 0
        new StageWeights { passive = 60f,  neutral = 30f, hostile = 10f }, // Stage 1
        new StageWeights { passive = 30f,  neutral = 40f, hostile = 30f }, // Stage 2
        new StageWeights { passive = 10f,  neutral = 30f, hostile = 60f }, // Stage 3
        new StageWeights { passive = 10f, neutral = 10f, hostile = 80f }, // Stage 4
    };

    [SerializeField] private float spawnInterval = 3f;
    private float timer = 3f;

    public int stage = 0;
    private GameObject playerObj;
    public int dogsSpawned = 0;
    private PlayerScript playerScript;

    void Start()
    {
        playerObj = GameObject.FindWithTag("Player");
        playerScript = playerObj.GetComponent<PlayerScript>();
        
    }

    void Update()
    {
        if (playerObj == null) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Vector2 randomPos = GetSpawnPosition();
        GameObject prefabToSpawn = PickPrefabForStage(stage);

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, randomPos, Quaternion.identity);
            dogsSpawned++;
        }

        timer = spawnInterval;

        if (playerScript != null)
        {
            if (playerScript.Dogs > 100)
                stage = 4;
            else if (playerScript.Dogs > 50)
                stage = 3;
            else if (playerScript.Dogs > 30)
                stage = 2;
            else if (playerScript.Dogs > 10)
                stage = 1;
            else
                stage = 0;
        }
        
    }

    private GameObject PickPrefabForStage(int currentStage)
    {
        int clampedStage = Mathf.Clamp(currentStage, 0, stageWeights.Length - 1);
        StageWeights weights = stageWeights[clampedStage];

        float total = weights.passive + weights.neutral + weights.hostile;
        if (total <= 0f) return null;

        float roll = Random.Range(0f, total);

        if (roll < weights.passive)
            return passive;
        if (roll < weights.passive + weights.neutral)
            return neutral;

        return hostile;
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 randomPos = new Vector2(
            Random.Range(playerObj.transform.position.x - 12, playerObj.transform.position.x + 12),
            Random.Range(playerObj.transform.position.y - 12, playerObj.transform.position.y + 12));
        while (Vector2.Distance(randomPos, playerObj.transform.position) <= 4)
        {

            randomPos = new Vector2(

                Random.Range(playerObj.transform.position.x - 12, playerObj.transform.position.x + 12),

                Random.Range(playerObj.transform.position.y - 12, playerObj.transform.position.y + 12));

        }
        return randomPos;
    }
}