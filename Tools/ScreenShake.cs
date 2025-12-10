using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance; // easy global access

    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.2f;

    private Vector3 initialPosition;
    private float shakeTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        initialPosition = transform.localPosition;
    }

    private void Update()
    {

        if (shakeTimer > 0)
        {
            transform.localPosition = initialPosition + Random.insideUnitSphere * shakeMagnitude;
            shakeTimer -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = initialPosition;
        }
    }


    public void Shake() // default shake
    {
        shakeDuration = 0.3f;
        shakeMagnitude = 0.4f;
        shakeTimer = shakeDuration;
    }
}
