using System.Collections;
using System.Collections.Generic;
using UnityEngine;  

public class RaycastGun : MonoBehaviour
{
    public float damage = 10f;
    public int bullets = 10;
    public bool isReloading = false;
    public float range = 100f;
    public float reloadTime = 0.8f;
    public AudioSource shot;

    public AudioSource empty;

    public AudioClip reload;
    public Animator gunAnimator;

    void Start()
    {
        gunAnimator = GetComponentInChildren<Animator>();
    }

   

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && bullets > 0 && !isReloading)
        {
           
            Shoot();
            shot.Play();

         
    }

    if (Input.GetButtonDown("Fire1") && bullets <= 0)
        {
            empty.Play();
        }

     if (Input.GetKeyDown(KeyCode.R) && bullets < 10)
        {
            StartCoroutine(Reload());
        }

 
    }

    IEnumerator Reload()
    {
        isReloading = true;
        gunAnimator.SetBool("Reloading?", true);
        bullets = 10;
        shot.PlayOneShot(reload);
        yield return new WaitForSeconds(gunAnimator.GetCurrentAnimatorStateInfo(0).length);
        gunAnimator.SetBool("Reloading?", false);
        isReloading = false;
    }

        void Shoot()
    {
        bullets--;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, range))
        {
            Debug.Log("Hit: " + hit.transform.name);

            // If the object has a health script
            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
}
}


