using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField][Range(0f, 1f)] private float volume = 0.8f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    [Header("Step Timing & Movement")]
    [SerializeField] private float stepInterval = 0.35f;
    [SerializeField] private float minMoveSpeed = 0.1f;
    [SerializeField] private Rigidbody2D rb2d;

    [Header("Optional Ground Check")]
    [SerializeField] private bool requireGrounded = false;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private float stepTimer;
    private Vector3 lastPosition;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (rb2d == null)
            rb2d = GetComponent<Rigidbody2D>();

        lastPosition = transform.position;
    }

    private void Update()
    {
        bool isMoving = IsPlayerMoving();
        bool isGrounded = !requireGrounded || IsGrounded();

        if (!isMoving || !isGrounded)
        {
            // Reset timer so a step plays promptly once movement resumes
            stepTimer = 0f;
            lastPosition = transform.position;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            PlayFootstep();
            stepTimer = stepInterval;
        }

        lastPosition = transform.position;
    }

    private bool IsPlayerMoving()
    {
        if (rb2d != null)
        {
            return Mathf.Abs(rb2d.linearVelocity.x) > minMoveSpeed;
        }

        float speed = (transform.position - lastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        return speed > minMoveSpeed;
    }

    private bool IsGrounded()
    {
        if (groundCheck == null)
            return true;

        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
    }

    private void PlayFootstep()
    {
        if (audioSource == null || footstepClips == null || footstepClips.Length == 0)
            return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        if (clip == null)
            return;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(clip, volume);
    }

    private void OnDrawGizmosSelected()
    {
        if (requireGrounded && groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
