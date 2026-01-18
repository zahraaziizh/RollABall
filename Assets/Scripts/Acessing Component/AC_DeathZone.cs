using UnityEngine;

public class AC_DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player jatuh ke bawah!");

            // Ambil GameManager di scene
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.TakeDamage(gm.maxHealth); // langsung game over
            }
        }
    }
}
