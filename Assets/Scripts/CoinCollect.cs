using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [Header("Optional FX")]
    public AudioClip pickSfx;
    public ParticleSystem pickVfx;
    public float destroyDelay = 0.05f;

    bool collected = false;
    Collider triggerCol;

    Renderer[] renderers;

    void Awake()
    {
        triggerCol = GetComponent<Collider>();
        if (triggerCol) triggerCol.isTrigger = true;
        renderers = GetComponentsInChildren<Renderer>(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // Accept: tagged Player OR has any of your car controller scripts on self/parent
        bool isPlayer =
            (other.attachedRigidbody && other.attachedRigidbody.CompareTag("Player")) ||
            other.GetComponentInParent<CarControllerArcadePlus>() != null ||
            other.GetComponentInParent<PrometeoCarController>() != null;

        if (!isPlayer) return;

        collected = true;
        Debug.Log($"[Coin] Collected by: {other.name}");

        // Count it
        if (CoinManager.instance != null) CoinManager.instance.AddCoin();

        // Visual/audio feedback
        if (triggerCol) triggerCol.enabled = false;
        foreach (var r in renderers) r.enabled = false;

        if (pickVfx != null)
        {
            pickVfx.transform.parent = null; // let it play out
            pickVfx.Play();
            Destroy(pickVfx.gameObject, 2f);
        }
        if (pickSfx != null)
            AudioSource.PlayClipAtPoint(pickSfx, transform.position, 0.9f);

        Destroy(gameObject, destroyDelay);
    }

#if UNITY_EDITOR
    // Draw trigger bounds to verify overlap
    void OnDrawGizmosSelected()
    {
        var col = GetComponent<SphereCollider>();
        if (col)
        {
            Gizmos.color = new Color(1f, 0.84f, 0f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireSphere(col.center, col.radius);
        }
    }
#endif
}
