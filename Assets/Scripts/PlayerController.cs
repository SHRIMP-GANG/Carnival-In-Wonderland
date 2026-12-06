using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] public float movementSpeed = 5.0f;
    private CharacterController cc;
    [SerializeField] public float stamina = 1f;
    public bool sprinting;
    private bool staminaPause;

    public enum PlayerState
    {
        IDLE, WALK, SPRINT
    };

    private PlayerState currentState = PlayerState.IDLE;
    public string currentStateStr;

    private const float walkSpeed = 5.0f;
    private const float sprintSpeed = 8.0f;

    private Camera cam;
    private Headbob hb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cc = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>();
    }

    // Update is called once per frame
    void Update()
    {

        if (currentState == PlayerState.SPRINT)
        {
            
            movementSpeed = sprintSpeed;
        }
        else
        {
            movementSpeed = walkSpeed;
            if (stamina < 1.0f)
            {

                stamina += Time.deltaTime / 24f;

                if (stamina > 0.2f)
                {

                    staminaPause = false;
                }
            }

        }

        Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        float cameraYRotation = Camera.main.transform.eulerAngles.y;
        transform.rotation = Quaternion.Euler(0, cameraYRotation, 0);
        cc.Move(move * movementSpeed * Time.deltaTime);



        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            currentState = PlayerState.WALK;
        }

        if (((Input.GetKey(KeyCode.LeftShift) && stamina > 0.01f) && currentState == PlayerState.WALK) && staminaPause == false)
        {

            // sprinting = true;

            currentState = PlayerState.SPRINT;

            stamina -= Time.deltaTime / 6f;

            if (stamina <= 0.01f)
            {

                staminaPause = true;
            }

        }
        else
        {

            currentState = PlayerState.IDLE;

        }

        currentStateStr = currentState.ToString();

        //MoveDirection = orientation



        /*if (Input.GetKey(KeyCode.W))
        {
            rb.linearVelocity = new Vector3(movementSpeed, rb.linearVelocity.y,rb.linearVelocity.z);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.linearVelocity = new Vector3(-movementSpeed, rb.linearVelocity.y,rb.linearVelocity.z);
        }
        if (Input.GetKey(KeyCode.A))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, movementSpeed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, -movementSpeed);
        }*/
    }
}
