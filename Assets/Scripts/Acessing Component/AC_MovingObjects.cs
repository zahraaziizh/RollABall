using UnityEngine;

public class AC_MovingObject : MonoBehaviour
{
    // Arah gerak (misal: Vector3.up, Vector3.right, atau custom)
    public Vector3 moveDirection = Vector3.up;

    // Kecepatan gerak (semakin besar, semakin cepat)
    public float speed = 2f;

    // Jarak maksimal pergerakan dari posisi awal
    public float distance = 3f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Hitung posisi target pakai PingPong (bolak-balik)
        float t = Mathf.PingPong(Time.time * speed, distance);
        Vector3 targetPos = startPos + moveDirection.normalized * t;
        transform.position = targetPos;
    }
}