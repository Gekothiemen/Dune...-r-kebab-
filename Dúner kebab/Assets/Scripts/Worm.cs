using System.Collections.Generic;
using UnityEngine;

public class Worm : MonoBehaviour, IKnifeDamageable
{
    [Header("Target & Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float jumpDelay = 0.4f;
    [SerializeField] private float breachCooldown = 2.5f;

    [Header("Jump / Breach Settings")]
    [SerializeField] private float jumpUpSpeed = 13f;
    [SerializeField] private float jumpHorizontalSpeed = 4f;
    [SerializeField] private float gravityScale = 2.5f;
    [SerializeField] private float burrowDepthOffset = 3.5f;

    [Header("Combat Settings")]
    [SerializeField, Min(1)] private int damage = 3;

    public int Damage => damage;

    private bool isDead;

    [Header("Worm Segments (Head first, Butt last)")]
    [SerializeField] private List<Transform> segments = new List<Transform>();
    [SerializeField] private float segmentSpacing = 0.85f;
    [SerializeField] private float minPathStep = 0.01f;
    [SerializeField] private bool rotateSegmentsToPath = true;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip burstSound;
    [SerializeField][Range(0f, 1f)] private float burstVolume = 1f;
    [SerializeField] private bool playWhenHeadCrossesSurface = false;

    private readonly List<Vector3> pathPoints = new List<Vector3>();

    private Vector3 undergroundOrigin;
    private Vector2 velocity;
    private bool isJumping;
    private bool isWaitingToJump;
    private bool hasPlayedBurstSoundThisJump;
    private float delayTimer;
    private float cooldownTimer;

    private Transform Head => (segments.Count > 0) ? segments[0] : null;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (Head != null)
            undergroundOrigin = Head.position;
        else
            undergroundOrigin = transform.position;

        ResetPathToHead();
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (isWaitingToJump)
        {
            delayTimer -= Time.deltaTime;
            if (delayTimer <= 0f)
            {
                isWaitingToJump = false;
                StartJump();
            }
            return;
        }

        if (!isJumping && cooldownTimer <= 0f && player != null && Head != null)
        {
            float distanceToPlayer = Vector2.Distance(Head.position, player.position);
            if (distanceToPlayer <= detectionRange)
            {
                isWaitingToJump = true;
                delayTimer = jumpDelay;
            }
        }
    }

    private void FixedUpdate()
    {
        if (Head == null || isDead)
            return;

        if (isJumping)
        {
            float previousY = Head.position.y;

            velocity.y += Physics2D.gravity.y * gravityScale * Time.fixedDeltaTime;
            Head.position += (Vector3)(velocity * Time.fixedDeltaTime);

            if (playWhenHeadCrossesSurface &&
                !hasPlayedBurstSoundThisJump &&
                previousY < undergroundOrigin.y &&
                Head.position.y >= undergroundOrigin.y)
            {
                PlayBurstSound();
            }

            RecordPathPoint(Head.position);


            if (rotateSegmentsToPath && velocity.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f;
                Head.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }

            if (velocity.y < 0f && Head.position.y <= undergroundOrigin.y - burrowDepthOffset)
            {
                FinishJump();
            }
        }

        UpdateBodySegments();
    }

    private void StartJump()
    {
        if (Head == null)
            return;

        isJumping = true;
        float directionX = 1f;
        if (player != null)
            directionX = Mathf.Sign(player.position.x - Head.position.x);
        if (directionX == 0f)
            directionX = 1f;

        velocity = new Vector2(directionX * jumpHorizontalSpeed, jumpUpSpeed);
        ResetPathToHead();

        if (!playWhenHeadCrossesSurface)
        {
            PlayBurstSound();
        }
    }

    private void PlayBurstSound()
    {
        if (hasPlayedBurstSoundThisJump)
            return;

        if (audioSource != null && burstSound != null)
        {
            audioSource.PlayOneShot(burstSound, burstVolume);
            hasPlayedBurstSoundThisJump = true;
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0)
            return;

        isDead = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void FinishJump()
    {
        isJumping = false;
        isWaitingToJump = false;
        hasPlayedBurstSoundThisJump = false;
        cooldownTimer = breachCooldown;
        velocity = Vector2.zero;

        if (Head != null)
        {
            Head.position = undergroundOrigin;
            Head.rotation = Quaternion.identity;
            ResetPathToHead();
            UpdateBodySegments();
        }
    }

    private void ResetPathToHead()
    {
        pathPoints.Clear();
        if (Head != null)
            pathPoints.Add(Head.position);
    }

    private void RecordPathPoint(Vector3 currentPos)
    {
        if (pathPoints.Count == 0)
        {
            pathPoints.Add(currentPos);
            return;
        }

        if (Vector3.Distance(pathPoints[0], currentPos) >= minPathStep)
        {
            pathPoints.Insert(0, currentPos);
        }
    }

    private void UpdateBodySegments()
    {
        if (segments.Count <= 1 || pathPoints.Count == 0 || Head == null)
            return;

        Vector3 fallbackDir = velocity.sqrMagnitude > 0.01f
            ? (Vector3)(-velocity.normalized)
            : Vector3.down;

        int pathIndex = 0;
        float accumulatedDistance = 0f;

        for (int i = 1; i < segments.Count; i++)
        {
            Transform currentSeg = segments[i];
            if (currentSeg == null)
                continue;

            float targetDistance = segmentSpacing * i;
            bool placedAlongPath = false;

            while (pathIndex < pathPoints.Count - 1)
            {
                float stepDist = Vector3.Distance(pathPoints[pathIndex], pathPoints[pathIndex + 1]);
                if (accumulatedDistance + stepDist >= targetDistance)
                {
                    float remaining = targetDistance - accumulatedDistance;
                    float t = stepDist > 0.0001f ? remaining / stepDist : 0f;
                    Vector3 targetPos = Vector3.Lerp(pathPoints[pathIndex], pathPoints[pathIndex + 1], t);

                    ApplySegmentTransform(currentSeg, targetPos);
                    placedAlongPath = true;
                    break;
                }

                accumulatedDistance += stepDist;
                pathIndex++;
            }

            if (!placedAlongPath)
            {
                Vector3 tailEnd = pathPoints[pathPoints.Count - 1];
                float extraDist = Mathf.Max(0f, targetDistance - accumulatedDistance);
                Vector3 fallbackPos = tailEnd + fallbackDir * extraDist;
                ApplySegmentTransform(currentSeg, fallbackPos);
            }
        }
    }

    private void ApplySegmentTransform(Transform seg, Vector3 targetPos)
    {
        if (rotateSegmentsToPath)
        {
            Vector3 dir = targetPos - seg.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                seg.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        seg.position = targetPos;
    }

    private void OnDrawGizmosSelected()
    {
        if (Head != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(Head.position, detectionRange);
        }
    }
}
