using System.Collections;
using UnityEngine;

public class PathFolllow : MonoBehaviour
{
    [SerializeField] float xPos; //= start position;
    [SerializeField] float zPos; //= start position;
    [SerializeField] float yPos; //Monster roam hight
    [SerializeField] GameObject destination;
    [SerializeField] GameObject player;
    [SerializeField] Vector3 playerPos;
    [SerializeField] Vector3 destPos;
    [SerializeField] int position = 0;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float moveSpeed = 2f;

    public Transform parentObject;
    public GameObject[] childObjects;
    private bool routine;
    private bool movingForward = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetImmediateChildren();
        rb = GetComponent<Rigidbody>();

        xPos = childObjects[0].transform.position.x;
        zPos = childObjects[0].transform.position.z;
        yPos = transform.position.y;

        playerPos = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);

        destination.transform.position = new Vector3(xPos, yPos, zPos);
        destPos = new Vector3(destination.transform.position.x, yPos, destination.transform.position.z);

        StartCoroutine(NextDestination());
        routine = true;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos;

        if (EnemyVision.canSeePlayer)
        {
            // Stop patrol coroutine if running
            if (routine)
            {
                StopAllCoroutines();
                routine = false;
            }

            // Update player position
            playerPos.x = player.transform.position.x;
            playerPos.z = player.transform.position.z;

            targetPos = playerPos;
        }
        else
        {
            // Restart patrol coroutine if stopped
            if (!routine)
            {
                StartCoroutine(NextDestination());
                routine = true;
            }

            // Update destination position
            destPos.x = destination.transform.position.x;
            destPos.z = destination.transform.position.z;

            targetPos = destPos;
        }

        // Calculate direction toward target
        Vector3 direction = (targetPos - rb.position).normalized;

        // Keep monster movement horizontal
        direction.y = 0f;

        // Move using Rigidbody
        Vector3 newPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);

        // Rotate toward target
        if (direction != Vector3.zero)
        {
            // Only calculate rotation around the Y axis
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                5f * Time.fixedDeltaTime
            ));
        }
    }
    
    void GetImmediateChildren()
    {
        int count = parentObject.childCount;
        childObjects = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            childObjects[i] = parentObject.GetChild(i).gameObject;
        }
    }

    IEnumerator NextDestination()
    {
        while (true)
        {
            yield return new WaitForSeconds(4);

            // Set destination to the current child position
            Vector3 waypoint = childObjects[position].transform.position;

            destination.transform.position = new Vector3(
                waypoint.x,
                yPos,
                waypoint.z
            );

            // Update destination tracking
            destPos = destination.transform.position;

            // Reverse direction at either end
            if (position == childObjects.Length - 1)
            {
                movingForward = false;
            }
            else if (position == 0)
            {
                movingForward = true;
            }

            // Move to the next child
            if (movingForward)
            {
                position++;
            }
            else
            {
                position--;
            }
        }
    }
}
