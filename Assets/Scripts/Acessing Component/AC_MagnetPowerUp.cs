using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class AC_MagnetPowerUp : MonoBehaviour
{
    public float magnetRadius = 5f;
    public float pullSpeed = 5f;
    public float powerUpDuration = 5f;
    public int maxPickupCount = 3;
    public ParticleSystem magnetEffect; // efek utama di player

    private bool isMagnetActive = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MagnetPowerUp") && !isMagnetActive)
        {
            StartCoroutine(ActivateMagnet());
            Destroy(other.gameObject);
        }
    }

    IEnumerator ActivateMagnet()
    {
        isMagnetActive = true;

        if (magnetEffect != null)
            magnetEffect.Play();

        float timer = 0f;

        while (timer < powerUpDuration)
        {
            Collider[] pickups = Physics.OverlapSphere(transform.position, magnetRadius);

            var validPickups = pickups
                .Where(p => p.CompareTag("PickUp"))
                .OrderBy(p => Vector3.Distance(transform.position, p.transform.position))
                .Take(maxPickupCount)
                .ToList();

            foreach (Collider pickup in validPickups)
            {
                // Gerakkan pickup ke arah player
                pickup.transform.position = Vector3.MoveTowards(
                    pickup.transform.position,
                    transform.position,
                    pullSpeed * Time.deltaTime
                );

                // Aktifkan efek partikel di prefab pickup
                ParticleSystem ps = pickup.GetComponent<ParticleSystem>();
                if (ps != null && !ps.isPlaying)
                {
                    ps.Play();
                }

                // Kalau sudah dekat banget ke player, hentikan efek dan destroy pickup
                if (Vector3.Distance(pickup.transform.position, transform.position) < 0.5f)
                {
                    if (ps != null)
                        ps.Stop();

                    Destroy(pickup.gameObject);
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (magnetEffect != null)
            magnetEffect.Stop();

        isMagnetActive = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}