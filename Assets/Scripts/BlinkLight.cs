using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
    public Light streetLight;
    public float blinkInterval = 1f; // ±ôºıÀÌ´Â °£°İ (ÃÊ)

    private float timer;

    void Start()
    {
        if (streetLight == null)
        {
            streetLight = GetComponent<Light>();
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= blinkInterval)
        {
            streetLight.enabled = !streetLight.enabled; // on/off ÀüÈ¯
            timer = 0f;
        }
    }
}
