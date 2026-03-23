using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float Range = 5f;

    public EnemySpawner spawner;

    public Transform Player;

    public bool PlayerInRange = false;

    public float speed;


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
            PlayerInRange = true;


            

            Player = other.gameObject.transform;

        }

    }
    
    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;

            Player = other.gameObject.transform;

        }

    }


    private void FixedUpdate()
    {
        if(spawner.PlayerDetected && !PlayerInRange)
        {

            Vector3 direccion = Player.position - transform.position;

            direccion.y = 0f;

            direccion.Normalize();

            transform.position += direccion * speed * Time.deltaTime;
        }
        
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, Range);


        if(PlayerInRange)
        {

            Gizmos.color = Color.green;

            Gizmos.DrawLine(transform.position, Player.position);

        }

    }

    
}
