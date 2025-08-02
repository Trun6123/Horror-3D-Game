using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Pistol : MonoBehaviour
{    
    public float shootCooldown = 0.75f; 
    public float shootRange = 250f;     

    public ParticleSystem impactEffect; 

    public static int currentAmmoInMag = 20;       
    public int damager;  
    public bool canShoot = true;       
    private float shootTimer;
    public TextMeshProUGUI amoo;

    public Transform cartridgeEjectionPoint; // Ejection point of the cartridge
    public GameObject cartridgePrefab; // Prefab of the cartridge
    public float cartridgeEjectionForce = 5f; // Force applied to the cartridge

    public Animator gun;
    public ParticleSystem muzzleFlash;
    public GameObject muzzleFlashLight;
    public AudioSource shoot;
    public AudioSource cannotShoot;

    void Start()
    {
        muzzleFlashLight.SetActive(false);
        muzzleFlash.gameObject.SetActive(false);
    }

    void Update()
    {
        currentAmmoInMag = Mathf.Max(0, currentAmmoInMag);
        // Check for shoot input
        if (Input.GetButtonDown("Fire1") && canShoot )
        {
            Shoot();
        }
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }
        amoo.text = currentAmmoInMag.ToString();
        if (PistolPickUp.hasPistol)
        {
            amoo.gameObject.SetActive(true);
        }
        else
        {
            amoo.gameObject.SetActive(false);
        }
    }

    void Shoot()
    {
        if (currentAmmoInMag > 0 && shootTimer <= 0f)
        {
            shoot.Play();
            muzzleFlash.gameObject.SetActive(true);
            muzzleFlash.Play();
            muzzleFlashLight.SetActive(true);
            gun.SetBool("shoot", true);

            RaycastHit hit;
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, shootRange))
            {
                if (hit.collider.CompareTag("NPC"))
                {
                    EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
                    if (enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(damager);
                        if (EnemyHealth.currentHealth > 0)
                        {
                            EnemyController controller = hit.collider.GetComponentInParent<EnemyController>();
                            if (controller != null)
                            {
                                controller.Alert(Camera.main.transform.position);
                            }
                        }
                    }
                }
                Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }

            GameObject cartridge = Instantiate(cartridgePrefab, cartridgeEjectionPoint.position, cartridgeEjectionPoint.rotation);
            Rigidbody cartridgeRigidbody = cartridge.GetComponent<Rigidbody>();
            cartridgeRigidbody.AddForce(cartridgeEjectionPoint.right * cartridgeEjectionForce, ForceMode.Impulse);

            StartCoroutine(endAnimations());
            StartCoroutine(endLight());

            currentAmmoInMag--;
            shootTimer = shootCooldown;
        }
        else
        {
            cannotShoot.Play();
            Debug.Log("Cannot shoot");
        }
    }


    IEnumerator endAnimations()
    {
        yield return new WaitForSeconds(.1f);
        gun.SetBool("shoot", false);
    }

    IEnumerator endLight()
    {
        yield return new WaitForSeconds(.1f);
        muzzleFlashLight.SetActive(false);
    }

}