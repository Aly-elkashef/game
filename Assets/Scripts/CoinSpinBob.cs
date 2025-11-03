using UnityEngine;

public class CoinSpinBob : MonoBehaviour
{
    [Header("Spin")]
    public float spinSpeed = 120f;     // degrees per second

    [Header("Bob")]
    public float bobAmplitude = 0.05f; // meters up/down
    public float bobFrequency = 1.5f;  // cycles per second
    public bool useLocalSpace = true;  // bob relative to parent

    private Vector3 basePos;
    private float phase;

    void OnEnable()
    {
        phase = Random.value * Mathf.PI * 2f; // de-sync multiple coins
        basePos = useLocalSpace ? transform.localPosition : transform.position;
    }

    void Update()
    {
        // spin    
        transform.Rotate(0f,spinSpeed * Time.deltaTime, 0f, Space.Self);

        // bob
        float y = Mathf.Sin((Time.time + phase) * bobFrequency * 2f * Mathf.PI) * bobAmplitude;
        if (useLocalSpace)
            transform.localPosition = new Vector3(basePos.x, basePos.y + y, basePos.z);
        else
            transform.position = new Vector3(basePos.x, basePos.y + y, basePos.z);
    }
}
