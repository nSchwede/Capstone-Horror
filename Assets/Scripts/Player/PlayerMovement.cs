namespace Player
{   
    using Unity.VisualScripting;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed;
        public float jumpForce;
        public float jumpCoolDown;
        public float airMult;
        public float speedmod = 1.0f;
        public bool readyJump = true;
        public bool sprinting;
        public static float soundlevel = 0f;

        [Header("Ground")]
        public float playerHeight;
        public float groundDrag;
        public LayerMask whatGround;
        public bool grounded;


        [Header("Keybinds")]
        public KeyCode jumpkey = KeyCode.Space;
        public KeyCode sprintkey = KeyCode.LeftShift;

        public Transform orientation;
        float horizontalInput;
        float verticalInput;
        Vector3 moveDirection;
        public Rigidbody rb;

        private void Start()
        {
            rb.freezeRotation = true;
            Physics.gravity = new Vector3(0f,-30f,0f);
        }

        private void Update()
        {
            // on ground check
            grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.75f + 0.2f, whatGround); 

            MyInput();
            SpeedControl();

            // apply drag as to not ice skate
            if(grounded)
                rb.linearDamping = groundDrag;
            else
                rb.linearDamping = 0;
        }

        private void FixedUpdate()
        {
            MovePlayer();
            if(soundlevel > 0 && !sprinting){soundlevel -= 0.04f;}
        } 

        private void MyInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");

            if(Input.GetKey(jumpkey) && readyJump && grounded)
            {
                readyJump = false;

                Jump();

                Invoke(nameof(ResetJump), jumpCoolDown);
            }
            if (Input.GetKey(sprintkey))
            {
                speedmod = 1.3f;
                sprinting = true;
            }
            if (Input.GetKeyUp(sprintkey))
            {
            speedmod = 1.0f;
            sprinting = false;
            }
            
        }

        private void MovePlayer()
        {
            // gives movement vector based on orientation of the camera in x z
            moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

            // applies the force that moves the player in the calculated direction

            // on ground
            if(grounded)
            {
                rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
                if(sprinting){soundlevel += 0.02f;}
            }
            else if(!grounded)
            {
                rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMult, ForceMode.Force);
                if(sprinting){soundlevel += 0.02f;}
            }
        }

        private void SpeedControl()
        {
            Vector3 flatVal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            // speed limit
            if(flatVal.magnitude > (moveSpeed * speedmod))
            {
                Vector3 limitedVal = flatVal.normalized * moveSpeed * speedmod;
                rb.linearVelocity = new Vector3(limitedVal.x, rb.linearVelocity.y, limitedVal.z);
            }
        }

        private void Jump()
        {
            //Debug.Log("youre trying at least");
            // reset y velocity
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }

        private void ResetJump()
        {
            readyJump = true;
        }
    }
}