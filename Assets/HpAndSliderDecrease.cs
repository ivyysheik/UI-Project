using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HpAndSliderDecrease : MonoBehaviour
{
    public Target tree;
    public TextMeshProUGUI life;
    public Slider healthSlider; 

    void Start()
    {
        


    }

    void Update()
    {
        life.text = tree.health.ToString() + "/1000";
        if (Input.GetKeyDown(KeyCode.F))
        { 

        }

}
}
