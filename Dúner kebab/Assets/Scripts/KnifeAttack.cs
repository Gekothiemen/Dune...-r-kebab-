using UnityEngine;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public interface IKnifeDamageable
{
    void TakeDamage(int amount);
}

public class KnifeAttack : MonoBehaviour
{
    [SerializeField] private Transform hitPoint;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private GameObject heldKnifeVisual;
    [SerializeField, Min(0.01f)] private float hitRadius = 0.4f;
    [SerializeField, Min(0f)] private float cooldown = 0.35f;
    [SerializeField, Min(1)] private int damage = 1;

    private float nextAttackTime;
    private Coroutine slash;
    public bool HasKnife { get; private set; }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            Attack();
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.F))
            Attack();
#endif
    }

    public bool TryEquipKnife()
    {
        if (HasKnife)
            return false;

        HasKnife = true;
        if (heldKnifeVisual != null)
            heldKnifeVisual.SetActive(true);

        return true;
    }

    public void Attack()
    {
        if (!HasKnife || slash != null || hitPoint == null || Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + cooldown;
        slash = StartCoroutine(Slash());
    }

    private IEnumerator Slash()
    {
        Transform blade = heldKnifeVisual != null ? heldKnifeVisual.transform : hitPoint;
        Vector3 restPosition = blade.localPosition;
        Quaternion restRotation = blade.localRotation;
        const float duration = 0.24f;
        bool landedHit = false;
        float elapsed = 0f;
        while (true)
        {
            float progress = Mathf.Clamp01(elapsed / duration);
            float reach = 0.38f * Mathf.Sin(progress * Mathf.PI);
            blade.localPosition = restPosition + new Vector3(reach, 0.55f * (1f - progress), 0f);
            blade.localRotation = restRotation * Quaternion.Euler(0f, 0f, Mathf.Lerp(-15f, -115f, progress));
            if (!landedHit)
                landedHit = TryHit();
            if (progress >= 1f)
                break;
            yield return null;
            elapsed += Time.deltaTime;
        }
        blade.localPosition = restPosition;
        blade.localRotation = restRotation;
        slash = null;
    }

    private readonly Collider2D[] contacts = new Collider2D[32];

    private bool TryHit()
    {
        Physics2D.SyncTransforms();
        var filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayers);
        filter.useTriggers = true;
        int count = Physics2D.OverlapCircle(hitPoint.position, hitRadius, filter, contacts);
        for (int index = 0; index < count; index++)
        {
            var target = contacts[index].GetComponentInParent<IKnifeDamageable>();
            if (target == null)
                continue;
            target.TakeDamage(damage);
            return true;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (hitPoint == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(hitPoint.position, hitRadius);
    }
}
