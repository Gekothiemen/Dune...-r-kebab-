using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KnifePickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        KnifeAttack knifeAttack = other.GetComponentInParent<KnifeAttack>();
        if (knifeAttack != null && knifeAttack.TryEquipKnife())
            Destroy(gameObject);
    }
}
