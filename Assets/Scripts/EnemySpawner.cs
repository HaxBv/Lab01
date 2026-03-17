using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private float currentTimer;
    public float TimeToSpawn = 2f;

    public float Range = 10f;
    public bool PlayerDetected;


    public GameObject EnemyReference;
    void Start()
    {
        GetComponent<SphereCollider>();
    }

    void Update()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if(PlayerDetected)
        {
            currentTimer = TimeToSpawn;
            currentTimer += Time.deltaTime;

            if (currentTimer >= TimeToSpawn)
            {
                GameObject obj = Instantiate(EnemyReference,transform);

                /*float newRangeX =Random.Range(0, Range);
                float newRangeY =Random.Range(0, Range);
                float newRangeZ =Random.Range(0, Range);
                obj.transform.position = new(newRangeX, newRangeY, newRangeZ);
                */

                Vector3 origin = transform.position;
                Vector3 dir = new Vector3(Random.Range(-1, 1),0, Random.Range(-1,1)).normalized;

                Vector3 finalPositon = origin + dir * Random.Range(0, Range);

                obj.transform.position = finalPositon;

                currentTimer = 0f;
                Debug.Log("EnemyCreate");


            }
        }    
        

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
