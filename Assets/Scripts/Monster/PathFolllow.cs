using System.Collections;
using UnityEngine;

public class PathFolllow : MonoBehaviour
{
    [SerializeField] int xPos = 10; //= start position;
    [SerializeField] int zPos = -12; //= start position;
    [SerializeField] float yPos; //Monster roam hight
    [SerializeField] GameObject destination;
    [SerializeField] GameObject player;
    [SerializeField] Vector3 playerPos;
    [SerializeField] Vector3 destPos;
    [SerializeField] int position = 1;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float moveSpeed = 2f;
    private bool routine;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        yPos = transform.position.y;
        playerPos = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);

        destination.transform.position = new Vector3(xPos, yPos, zPos);
        destPos = new Vector3(destination.transform.position.x, yPos, destination.transform.position.z);

        StartCoroutine(NextDestination());
        routine = true;
    }
        /**
        yPos = transform.position.y;
        playerPos = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        destination.transform.position = new Vector3(xPos, yPos, zPos);
        destPos = new Vector3(destination.transform.position.x, yPos, destination.transform.position.z);
        StartCoroutine(NextDestination());
        routine = true;
        **/

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos;

        if (EnemyVision.canSeePlayer)
        {
            // Stop patrol coroutine if running
            if (routine)
            {
                StopCoroutine(NextDestination());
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
        /**
        if(EnemyVision.canSeePlayer)
        {
            // startcorroutine if it is stopped
            if(routine){StopCoroutine(NextDestination());}
            // updates vector x and z coordinates for player pos
            playerPos.x = player.transform.position.x;
            playerPos.z = player.transform.position.z;
            // rotate to look and move toward target
            transform.LookAt(playerPos);
            transform.position = Vector3.MoveTowards(transform.position, playerPos, 0.035f);
        }
        else if(!EnemyVision.canSeePlayer)
        {
            // startcorroutine if it is stopped
            if(!routine){StartCoroutine(NextDestination());}
            // updates destination x and z coordinates
            destPos.x = destination.transform.position.x;
            destPos.z = destination.transform.position.z;
            // rotate to look and move toward target 
            transform.LookAt(destPos);
            transform.position = Vector3.MoveTowards(transform.position, destPos, 0.035f);
        }
        **/
    }

    IEnumerator NextDestination()
    {
        if (position == 1)
        {
            yield return new WaitForSeconds(3);
            xPos = 10;
            zPos = -12;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position += 1;
        }
        if (position == 2)
        {
            yield return new WaitForSeconds(3);
            xPos = 30;
            zPos = -33;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position += 1;
        }
        if (position == 3)
        {
            yield return new WaitForSeconds(3);
            xPos = -30;
            zPos = -33;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position += 1;
        }
        if (position == 4)
        {
            yield return new WaitForSeconds(3);
            xPos = -30;
            zPos = 30;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position += 1;
        }
        if (position == 5)
        {
            yield return new WaitForSeconds(3);
            xPos = 0;
            zPos = 0;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position += 1;
        }
        if (position == 6)
        {
            yield return new WaitForSeconds(3);
            xPos = -10;
            zPos = -30;
            destination.transform.position = new Vector3(xPos, yPos, zPos);
            position = 1;
        }
    }

}
