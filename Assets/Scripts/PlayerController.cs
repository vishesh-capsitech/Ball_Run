
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float sideSpeed = 5f;
    public float smoothReturnSpeed = 5f;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

        if (!isGrounded)
        {
            Debug.Log("Not grounded");
        }

        float targetX = 0f;

        if (Input.GetMouseButton(0))
        {
            if (Input.mousePosition.x < Screen.width / 2)
            {
                targetX = -sideSpeed;
            }
            else
            {
                targetX = sideSpeed;
            }
        }


        BallMovement(targetX);
    }


    void BallMovement(float targetX)
    {

        float newX = Mathf.Lerp(rb.linearVelocity.x, targetX, smoothReturnSpeed * Time.fixedDeltaTime);

        rb.AddForce(Vector3.forward * forwardSpeed, ForceMode.Acceleration);

        rb.linearVelocity = new Vector3(newX, rb.linearVelocity.y, rb.linearVelocity.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            Debug.Log("Grounded");
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("exit Grounded");
        }
    }

}