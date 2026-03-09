using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanMovement : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] Transform groundCheck;
    [SerializeField] Animator anim;
    [SerializeField] LayerMask groundMask;


    [SerializeField] float speed = 7f, gravity = -9.81f;
    bool isGrounded;

    Vector3 velocity;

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

    private void FixedUpdate()
    {
        float y_input = Input.GetAxis("Vertical");
        float x_input = Input.GetAxis("Horizontal");


        if (controller.isGrounded)
            velocity.y = 0f;
        else
        {
            velocity.y = controller.velocity.y;
            velocity.y += gravity * Time.fixedDeltaTime;
        }



        Vector3 move = Camera.main.transform.right * x_input + Camera.main.transform.forward * y_input;

        Vector3 lookDirection = new Vector3(move.x, 0, move.z);
        if (lookDirection != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), 0.15f);



        //anim.SetFloat("Move", controller.velocity.magnitude / speed);

        move.Normalize();
        move.y = velocity.y;
        controller.Move(move * speed * Time.fixedDeltaTime);
    }
}
