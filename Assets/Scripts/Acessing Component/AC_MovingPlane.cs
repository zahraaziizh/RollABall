using UnityEngine;

public class MovingPlane : MonoBehaviour
{
    public float amplitude = 1f;      // Tinggi gelombang (naik-turun)
    public float frequency = 1f;      // Kecepatan gerakan (berapa kali per detik)
    public Vector3 direction = Vector3.up; // Arah gerak: up, forward, side, dll

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Gerakan sinusoidal: posisi awal + (arah * amplitudo * sin(waktu * frekuensi))
        float offset = amplitude * Mathf.Sin(Time.time * frequency);
        transform.position = startPos + direction.normalized * offset;
    }
}