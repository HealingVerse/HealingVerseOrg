using UnityEngine;

public class NpcPathFollower : MonoBehaviour
{
    public Transform[] waypoints;
    public float moveSpeed = 0.5f;
    public float rotationSpeed = 5f;
    public float arriveThreshold = 0.2f;

    private int currentTargetIndex = 0;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentTargetIndex];

        Vector3 direction = (target.position - transform.position).normalized;
        Vector3 flatDirection = new Vector3(direction.x, 0, direction.z);

        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        if (flatDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }


        anim.SetFloat("Speed", 1f);
        anim.SetFloat("Side", 0);
        anim.SetFloat("run", 0);

        if (Vector3.Distance(transform.position, target.position) < arriveThreshold)
        {
            moveSpeed = 0.1f;
            currentTargetIndex = (currentTargetIndex + 1) % waypoints.Length;
            anim.SetFloat("Speed", 0f);
            anim.SetFloat("Side", 1f);
        }
        else
            moveSpeed = 0.5f;
    }
}