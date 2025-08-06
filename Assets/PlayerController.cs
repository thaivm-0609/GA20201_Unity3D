using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    Animator animator; //khai bao animator
    CharacterController controller; //khao bao controller quan li di chuyen nhan vat
    public ParticleSystem jumpParticle;

    float currentSpeed = 0f; //toc do hien tai cua nhan vat
    float walkSpeed = 2f; //toc do khi nhan vat di bo
    float runSpeed = 10f; //toc do khi nhan vat chay
    float acceleration = 4f; //gia toc: toc do tang toc

    private bool isJumping = false;
    private bool isBoosting = false;
    private Coroutine boostCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        //khi ng dung bam phim space => kich hoat animation jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
            isJumping = true;
        }

        //them kiem tra logic de kich hoat particle
        if (isJumping && controller.isGrounded)
        {
            jumpParticle.Play();
            isJumping = false;
        }

        //if (Input.GetKey(KeyCode.W))
        //{
        //    animator.SetBool("isRunning", true); //khi bam nut w chuyen trang thai running
        //} else
        //{
        //    animator.SetBool("isRunning", false); //ngc lai thi chuyen ve trang thai idle
        //}
        //bat su kien nhan vat di chuyen
        Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (move.magnitude > 0f) {

            Vector3 moveDir = transform.TransformDirection(move).normalized;

            //doi huong nhan vat
            Quaternion toRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, 5f * Time.deltaTime);

            //thay doi toc do khi ng dung bam nut Shift
            float baseSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            float targetSpeed = isBoosting ? baseSpeed * 2f : baseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
            //thay doi vi tri nhan vat 
            controller.Move(moveDir * currentSpeed * Time.deltaTime);
            //kiem tra toc do de gan animation phu hop
            if (currentSpeed > walkSpeed) //neu toc do hien tai > toc do di bo => dang chay
            {
                animator.SetBool("isRunning", true);
            } else
            {
                animator.SetBool("isRunning", false);
                animator.SetBool("isWalking", true);
            }
        } else
        {
            animator.SetBool("isWalking", false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boost")) {
            if (boostCoroutine != null) StopCoroutine(boostCoroutine);
            boostCoroutine = StartCoroutine(BoostSpeed(2f));
        }
    }

    private IEnumerator BoostSpeed(float duration)
    {
        isBoosting = true;
        yield return new WaitForSeconds(duration);
        //tat boosting sau khoang thoi gian duration
        isBoosting = false;
        boostCoroutine = null;
    } 
}
