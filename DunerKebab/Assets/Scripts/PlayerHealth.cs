using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;

    public int MaxHealth => maxHealth;
    public int CurrentHealth;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Worm worm = collision.collider.GetComponentInParent<Worm>();

        if (worm != null && worm.isActiveAndEnabled)
        {
            TakeDamage(1);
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
            //yield return new WaitForSeconds(2f);
        }
        
    }
}