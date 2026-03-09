using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatMovement : MonoBehaviour
{

    #region Fields

    // Referenced Components
    [Header("Referenced Components")]
    [SerializeField] CharacterController controller;

    [SerializeField] Transform groundCheck;
    [SerializeField] Animator anim;
    [SerializeField] LayerMask groundMask;



    [Header("Movement Variables")]
    [SerializeField] float speed = 7f, gravity = -9.81f;
    [SerializeField] float jumpHeight;
    bool isGrounded, canJump;

    Vector3 velocity;

    #endregion



    #region Unity Processing Methods

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
      
    }



    // Will refine it later.
    private void FixedUpdate()
    {
        float y_input = Input.GetAxis("Vertical");
        float x_input = Input.GetAxis("Horizontal");




        if (controller.isGrounded)
        {
            if (Input.GetKeyUp(KeyCode.Space))
            {
                print("Jump kr rha he ustaad");
                canJump = false;
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity * Time.fixedDeltaTime);
            }
            else
            {
                velocity.y = -2f;
                canJump = true;
            }
        }
        else
        {
            velocity.y += gravity * Time.fixedDeltaTime;
        }



        Vector3 move = Camera.main.transform.right * x_input + Camera.main.transform.forward * y_input;
       
        Vector3 lookDirection = new Vector3(move.x, 0, move.z);
        if (lookDirection != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), 0.15f);



        anim.SetFloat("Move", controller.velocity.magnitude / speed);

        move.y = velocity.y;
        controller.Move(move * speed * Time.fixedDeltaTime);
    }


    #endregion
}


