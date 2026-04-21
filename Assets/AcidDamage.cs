using EasyPeasyFirstPersonController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AcidDamage : MonoBehaviour
{
    public FirstPersonController Player;
    public bool inPoison = false;
    public GameObject takingDamageImage;
    public AudioSource playerPain;
    // Start is called before the first frame update
    public void OnTriggerEnter(Collider other)
    {
        
        inPoison = true;
        StartCoroutine(Poison());
    }

    public void OnTriggerExit(Collider other)
    {
        inPoison = false;
    }



    IEnumerator Poison()
    {
        while (inPoison == true)
        {
            playerPain.Play();
            takingDamageImage.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            takingDamageImage.SetActive(false);

            Player.playerHealth -= 15;
            
            
            Player.playerHealthSlider.value -= 0.09f;

            yield return new WaitForSeconds(0.5f);

        }

        

        yield return null;
    }
}
