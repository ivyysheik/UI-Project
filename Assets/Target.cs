using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Target : MonoBehaviour
{
    public float health = 1000;
    public Slider TreeSlider;
    private float targetSliderValue;
    private float sliderVelocity;
    public float smoothDampTime = 0.3f;
    public float depletionTime = 3f;

    public void TakeDamage(float amount)
    {
        targetSliderValue -= 0.1f;
        health -= amount;

        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    void Start()
    {
        if (TreeSlider != null)
        {
            targetSliderValue = TreeSlider.value;
        }
    }

    void Update()
    {
        if (TreeSlider != null)
        {
            TreeSlider.value = Mathf.SmoothDamp(TreeSlider.value, targetSliderValue, ref sliderVelocity, smoothDampTime);
        }

      
    }

}