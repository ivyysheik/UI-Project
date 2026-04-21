using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class firedash : MonoBehaviour
{
    public Slider fireDashSlider;
    public GameObject filter;
    public GameObject player;
    public float dashDistance = 5f;
    private float targetSliderValue;
    private float sliderVelocity;
    public float smoothDampTime = 0.2f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && fireDashSlider.value == 0) 
        {
            Vector3 direction = Camera.main.transform.forward;
            Vector3 targetPosition = player.transform.position + direction * dashDistance;
            
            RaycastHit hit;
            if (Physics.Raycast(player.transform.position, direction, out hit, dashDistance))
            {
                // Move to just before the collision point
                player.transform.position = hit.point - direction * 0.1f;
            }
            else
            {
                // No collision, move to target
                player.transform.position = targetPosition;
            }
            
            StartCoroutine(firedashCoroutine());
        }


    }

    void Start()
    {
        if (fireDashSlider != null)
        {
            targetSliderValue = fireDashSlider.value;
        }
    }

    void LateUpdate()
    {
        if (fireDashSlider != null)
        {
            fireDashSlider.value = Mathf.SmoothDamp(fireDashSlider.value, targetSliderValue, ref sliderVelocity, smoothDampTime);
        }
    }

    IEnumerator firedashCoroutine()
    {
        filter.SetActive(true);
        
        float startValue = 1f;
        float endValue = 0f;
        float duration = 5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            targetSliderValue = Mathf.Lerp(startValue, endValue, elapsed / duration);
            yield return null;
        }
        
        targetSliderValue = 0f;
        fireDashSlider.value = 0f;
        filter.SetActive(false);
    }
}
 
