using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float Range = 5f;

    public EnemySpawner spawner;

    public Transform Player;

    bool PlayerDetected = false;

    private void Awake()
    {
   


        GetComponent<SphereCollider>().radius = Range;


    }
    void Start()
    {
        

    }
    public void Set(EnemySpawner spawner)
    {
        this.spawner = spawner;
    }


    void Update()
    {




        

;
    }


    private void OnDestroy()
    {
        spawner.currentEnemiesOnScreen--;
        Debug.Log("enemieDestroy");
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerDetected = true;

            Player = other.gameObject.transform;

        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            PlayerDetected = false;
            Player = null;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, Range);


        if(PlayerDetected)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawLine(transform.position, Player.position);
        }
           
    }

    
}
