using UnityEngine;

public class Grenade3D : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float fuseTime = 3f;
    public float explosionRadius = 5f;
    public float explosionForce = 700f;
    public LayerMask damageLayers;
    public GameObject explosionEffect;

    [Header("Audio")]
    public AudioClip throwSound;
    public AudioClip explosionSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (throwSound != null)
            audioSource.PlayOneShot(throwSound);

        Invoke("Explode", fuseTime);
    }

    void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.angularVelocity *= 0.9f;
        }
    }

    void Explode()
    {
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        if (explosionSound != null)
        {
            audioSource.PlayOneShot(explosionSound);
            Invoke("destroyG", explosionSound.length); 
        }
        else
        {
            destroyG();
        }



        SimpleCameraShake camShake = Camera.main.GetComponent<SimpleCameraShake>();
        if (camShake != null)
        {
            camShake.TriggerShake(0.3f, 0.2f); 
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, damageLayers);
        foreach (Collider nearby in colliders)
        {
            Rigidbody rb = nearby.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            if (nearby.CompareTag("Destructible"))
                Destroy(nearby.gameObject);
        }
        //if (explosionSound != null)
        //    Destroy(gameObject, explosionSound.length-2f);
        //else
        //    Destroy(gameObject);
    }

    void destroyG()
    {
        Destroy(this.gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
