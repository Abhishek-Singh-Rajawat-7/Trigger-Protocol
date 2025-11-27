using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    private GameObject targetObject;

    PlayerHealth ph;
    NavMeshAgent agent;
    EnemyHealth em;
    const string PLAYER_TAG = "Player";

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        em = GetComponent<EnemyHealth>();
    }

    private void Start()
    {
        ph = FindFirstObjectByType<PlayerHealth>();
        targetObject = GameObject.Find("PlayerCapsule");

    }
    private void Update()
    {   
        agent.SetDestination(targetObject.transform.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag(PLAYER_TAG))
        {   
            ph.TakeDamage(4);
            em.SelfDestory();
        }
    }

}
