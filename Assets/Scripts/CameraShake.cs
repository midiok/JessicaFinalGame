using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float intensity = 0.1f;
    public float speed = 20f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float x = Mathf.PerlinNoise(Time.time * speed, 0f) - 0.5f;
        float y = Mathf.PerlinNoise(0f, Time.time * speed) - 0.5f;
        transform.localPosition = startPos + new Vector3(x, y, 0) * intensity;
    }
}