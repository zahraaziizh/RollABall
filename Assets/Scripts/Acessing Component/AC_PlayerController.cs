using UnityEngine;
using UnityEngine.InputSystem;

public class AC_PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private bool isGrounded = true;
    public float jumpForce = 5f;
    private bool isPaused = false;

    public AudioClip pickupSound;
    private AudioSource audioSource;

    private float movementX;
    private float movementY;

    // DASH & BREAK
    public float dashForce = 15f;
    public float dashCooldown = 1f;
    private bool canDash = true;
    private bool isDashing = false;

    public float breakMultiplier = 0.2f; // 0.2 = 80% perlambatan

    public GameObject Setting;
    public GameManager gameManager;
    public ParticleSystem jumpEffect;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump()
    {
        if (!isPaused && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;

            if (jumpEffect != null)
            {
                Vector3 effectPos = transform.position + Vector3.down * 0.3f;
                ParticleSystem effect = Instantiate(jumpEffect, effectPos, Quaternion.identity);
                effect.Play();
                Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isPaused) return;

        // Jangan beri gaya saat sedang dash (opsional, tapi lebih halus)
        if (!isDashing)
        {
            Vector3 movement = new Vector3(movementX, 0f, movementY);
            float playerSpeed = Setting.GetComponent<AC_SettingController>().playerSpeed;
            rb.AddForce(movement * playerSpeed);
        }
    }

    // DASH LOGIC
    System.Collections.IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        // Arah dash: berdasarkan input arah saat ini
        Vector3 dashDirection = new Vector3(movementX, 0, movementY).normalized;
        if (dashDirection == Vector3.zero) dashDirection = transform.forward; // fallback ke depan

        rb.velocity = Vector3.zero; // reset kecepatan dulu
        rb.AddForce(dashDirection * dashForce, ForceMode.Impulse);

        yield return new WaitForSeconds(0.1f); // durasi efek "boost"
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    // BREAK LOGIC
    void ApplyBreak()
    {
        rb.velocity *= breakMultiplier;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            audioSource.PlayOneShot(pickupSound);
            gameManager?.CollectPickup();
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            gameManager?.TakeDamage(1);
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void Update()
    {
        // JUMP 
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OnJump();
        }

        // DASH Left Shift
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !isPaused && canDash && !isDashing)
        {
            StartCoroutine(Dash());
        }

        // BREAK Left Control
        if (Keyboard.current.leftCtrlKey.isPressed && !isPaused)
        {
            ApplyBreak();
        }
    }
}