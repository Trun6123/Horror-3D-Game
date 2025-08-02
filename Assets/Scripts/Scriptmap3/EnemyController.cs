using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform[] waypoints;
    public float idleTime = 2f;
    public float walkSpeed = 2f;
    public float chaseSpeed = 4f;
    public float sightDistance = 10f;
    public float viewAngle = 90f;
    private LayerMask obstacleMask;

    public AudioSource idleSource;
    public AudioSource walkSource;
    public AudioSource chaseSource;
    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;
    private float idleTimer = 0f;
    private int currentWaypointIndex = 0;

    private enum EnemyState { Idle, Walk, Chase }
    private EnemyState currentState = EnemyState.Idle;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
        obstacleMask = LayerMask.GetMask("Obstacle");
        agent.speed = walkSpeed;
        NextWaypoint();
    }

    private void Update()
    {
        if (EnemyHealth.isDead)
        {   
            agent.isStopped = true; // Ngừng di chuyển
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsChasing", false);

            if (idleSource.isPlaying) idleSource.Stop();
            if (walkSource.isPlaying) walkSource.Stop();
            if (chaseSource.isPlaying) chaseSource.Stop();
            return;
        }
        switch (currentState)
        {
            case EnemyState.Idle: HandleIdle(); break;
            case EnemyState.Walk: HandleWalk(); break;
            case EnemyState.Chase: HandleChase(); break;
        }
    }

    private void HandleIdle()
    {
        idleTimer += Time.deltaTime;
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsChasing", false);

        PlaySound(idleSource, walkSource, chaseSource);
        if (idleTimer >= idleTime)
            NextWaypoint();

        TryDetectPlayer();
    }

    private void HandleWalk()
    {
        idleTimer = 0f;
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsChasing", false);

        PlaySound(walkSource, idleSource, chaseSource);
        if (agent.remainingDistance <= agent.stoppingDistance)
            currentState = EnemyState.Idle;

        TryDetectPlayer();
    }

    private void HandleChase()
    {
        idleTimer = 0f;
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsChasing", true);

        PlaySound(chaseSource, idleSource, walkSource);
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) > sightDistance)
        {
            agent.speed = walkSpeed;
            currentState = EnemyState.Walk;
        }
    }

    private void PlaySound(AudioSource toPlay, params AudioSource[] toStop)
    {
        if (!toPlay.isPlaying)
            toPlay.Play();
        foreach (var s in toStop)
            if (s.isPlaying)
                s.Stop();
    }

    private void TryDetectPlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f; 
        Vector3 directionToPlayer = (player.position - origin).normalized;
        float distanceToPlayer = Vector3.Distance(origin, player.position);
        if (distanceToPlayer <= sightDistance)
        {
            if (Vector3.Angle(transform.forward, directionToPlayer) < viewAngle / 2f)
            {
                RaycastHit hit;
                if (Physics.Raycast(origin, directionToPlayer, out hit, sightDistance))
                {
                    if (hit.collider.CompareTag("Player"))
                    {
                        currentState = EnemyState.Chase;
                    }
                   
                }
            }
        }
    }



    private void NextWaypoint()
    {
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        currentState = EnemyState.Walk;
    }

    private void OnDrawGizmos()
    {
        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
            Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

            Gizmos.DrawRay(transform.position, leftBoundary * sightDistance);
            Gizmos.DrawRay(transform.position, rightBoundary * sightDistance);
        }
    }

    public void Alert(Vector3 playerPosition)
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(playerPosition);
        currentState = EnemyState.Chase;
        Vector3 direction = (playerPosition - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
    }

}
