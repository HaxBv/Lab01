using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class EnemySpawner : MonoBehaviour
{
    public float currentTimer;
    public float TimeToSpawn = 2f;

    public float Range = 10f;
    public bool PlayerDetected;
    public int AmountEnemiesToSpawn;

    public int MaxEnemiesOnScreen;
    public int currentEnemiesOnScreen;


    public Transform PlayerReference;

    public GameObject EnemyReference;
    void Start()
    {
        GetComponent<SphereCollider>().radius=Range;
        
    }

    void Update()
    {
        if (PlayerDetected)
        {
            currentTimer += Time.deltaTime;

            if (currentTimer > TimeToSpawn)
            {
                if (currentEnemiesOnScreen < MaxEnemiesOnScreen)
                {
                    for (int i = 0; i < AmountEnemiesToSpawn; i++)
                    {

                        SpawnEnemy();

                        currentTimer = 0f;

                        currentEnemiesOnScreen ++;

                        Debug.Log("EnemyCreate");
                    }
                }

            }
        }
    }


    public void SpawnEnemy()
    {

        GameObject obj = Instantiate(EnemyReference);



        Vector3 origin = transform.position;
        Vector3 dir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;

        Vector3 finalPositon = origin + dir * Random.Range(0, Range);

        obj.transform.position = finalPositon;


        Enemy enemy = obj.GetComponent<Enemy>();


        enemy.spawner = this;
        enemy.Player = PlayerReference;


    }
    public void OnTriggerEnter(Collider other)
    {


        if(other.CompareTag("Player"))
        {
            PlayerDetected = true;

            Debug.Log("Player Enter");
        }

    }
    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            PlayerDetected = false;
            Debug.Log("Player Exit");
        }
        
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, Range);
    }

}
