using UnityEngine;

public class Grounder : MonoBehaviour
{
    [Header("Ground")]
    public LayerMask whatGround;
    public bool groundedClose;
    public bool groundedFar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, Vector3.down * 5, Color.red, 1f);
        groundedFar = Physics.Raycast(transform.position, Vector3.down, 0.2f, whatGround);
        groundedClose = Physics.Raycast(transform.position, Vector3.down, 0.1f, whatGround);
        if (groundedClose)
        {
            transform.position = Vector3.MoveTowards(transform.position, Vector3.down, 0.04f);
        }
        else if (!groundedFar)
        {
            transform.position = Vector3.MoveTowards(transform.position, Vector3.up, 0.04f);
        }
    }
}
