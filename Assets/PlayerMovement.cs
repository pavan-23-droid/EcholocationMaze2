using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    private Rigidbody rb;
    private Vector3 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Restores normal mouse cursor in case it was locked earlier
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(x, 0f, z).normalized;
        if(Input.GetKeyDown(KeyCode.Escape))
        {Application.Quit();}
    }
    void FixedUpdate()
    {
        // Note: Use rb.velocity if on Unity 2023 or older
        rb.linearVelocity = moveInput * moveSpeed;
    }
}