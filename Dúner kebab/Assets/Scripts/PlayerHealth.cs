using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;

    private float nextWormHitTime;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public event System.Action Died;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Worm worm = collision.collider.GetComponentInParent<Worm>();

        if (worm != null && worm.isActiveAndEnabled && Time.time >= nextWormHitTime)
        {
            nextWormHitTime = Time.time + 0.75f;
            TakeDamage(worm.Damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth == 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        if (CurrentHealth == 0)
        {
            Camera followCamera = GetComponentInChildren<Camera>();

            if (followCamera != null)
            {
                followCamera.transform.SetParent(null, true);
            }

            gameObject.SetActive(false);
            Died?.Invoke();
        }
        
    }
}