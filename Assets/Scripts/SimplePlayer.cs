using UnityEngine;

public class SimplePlayer : MonoBehaviour
{
    public float walkSpeed = 5f;      // Rychlost chůze
    public float sprintSpeed = 10f;    // Rychlost sprintu
    public float jumpHeight = 1.2f;    // Výška skoku (vyladěná podle tebe)
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start() {
        controller = GetComponent<CharacterController>();
    }

    void Update() {
        // Kontrola země
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;

        // --- SPRINT LOGIKA ---
        // Pokud držíme LeftShift, použije se sprintSpeed, jinak walkSpeed
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        // Pohyb (WASD / Šipky)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Pohybujeme se směrem, kam se postava dívá (transform.forward)
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Skákání
        if (Input.GetButtonDown("Jump") && isGrounded) {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravitace
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}