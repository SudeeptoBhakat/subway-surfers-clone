using UnityEngine;
using System.Collections;

public class RunnerPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 8f;
    public float laneDistance = 2f;
    public float horizontalSmooth = 10f;
    public float jumpForce = 6f;
    public float gravity = -22f;
    public float slideDuration = 0.68f;

    [Header("References")]
    // public Animator animator;
    public CharacterController controller;

    private int desiredLane = 1; // 0 = Left, 1 = Middle, 2 = Right
    private float verticalVelocity = 0f;
    private bool isSliding = false;

    [Header("Swipe Settings")]
    private Vector2 startTouchPosition;
    private Vector2 swipeDelta;
    public bool isSwiping = false;
    public float swipeThreshold = 50f;

    void Start()
    {
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        PlayerMovement();
        PcControls();
        DetectSwipe();
    }


    private void PlayerMovement()
    {
        if (controller == null || !controller.enabled) return;

        // Forward motion
        Vector3 move = Vector3.zero;
        move.z = forwardSpeed;

        // Horizontal lane movement
        float targetX = (desiredLane - 1) * laneDistance;
        float newX = Mathf.Lerp(transform.position.x, targetX, horizontalSmooth * Time.deltaTime);
        move.x = (newX - transform.position.x) / Time.deltaTime;

        // Vertical motion
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -1f;
            // animator.SetBool("IsJumping", false);
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        move.y = verticalVelocity;

        // Apply movement
        controller.Move(move * Time.deltaTime);
    }

    public void PcControls()
    {
#if UNITYEDITOR || UNITY_STANDALONE
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            desiredLane = Mathf.Min(desiredLane + 1, 2);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            desiredLane = Mathf.Max(desiredLane - 1, 0);
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Slide();
        }

#endif
    }

    public void Jump()
    {
        if (!controller.isGrounded) return;
        verticalVelocity = jumpForce;
        // animator.SetBool("IsJumping", true);
    }

    public void Slide()
    {
        if (!isSliding && controller.isGrounded)
        {
            StartCoroutine(DoSlide());
        }
    }

    private IEnumerator DoSlide()
    {
        if (isSliding)
            yield break;

        isSliding = true;

        float originalHeight = controller.height;
        Vector3 originalCenter = controller.center;
        Quaternion originalRotation = transform.rotation;

        try
        {
            controller.height = originalHeight * 0.5f;
            controller.center = new Vector3(
                originalCenter.x,
                originalCenter.y * 5f,
                originalCenter.z
            );

            Quaternion slideRotation = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);
            transform.rotation = slideRotation;

            yield return new WaitForSeconds(slideDuration);
        }
        finally
        {
            controller.height = originalHeight;
            controller.center = originalCenter;
            transform.rotation = originalRotation;

            isSliding = false;
        }
    }



    void DetectSwipe()
    {
        if (Input.touches.Length <= 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase == TouchPhase.Began)
        {
            isSwiping = true;
            startTouchPosition = touch.position;
        }
        else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Ended)
        {
            swipeDelta = touch.position - startTouchPosition;
            if (isSwiping && swipeDelta.magnitude > swipeThreshold)
            {
                float x = swipeDelta.x;
                float y = swipeDelta.y;
                if (Mathf.Abs(x) > Mathf.Abs(y))
                {
                    if (x > 0)
                    {
                        desiredLane = Mathf.Min(desiredLane + 1, 2);
                    }
                    else
                    {
                        desiredLane = Mathf.Max(desiredLane - 1, 0);
                    }
                }
                else
                {
                    if (y > 0)
                    {
                        Jump();
                    }
                    else
                    {
                        Slide();
                    }
                }
                isSwiping = false;
            }
            if (touch.phase == TouchPhase.Ended)
            {
                isSwiping = false;
            }
        }
    }

}
