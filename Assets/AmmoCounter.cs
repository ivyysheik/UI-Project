using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AmmoCounter : MonoBehaviour
{
    public RaycastGun gun;
    public TextMeshProUGUI ammoText;
    // Start is called before the first frame update
    void Start()
    {
      

    }

    // Update is called once per frame
    void Update()
    {
        ammoText.text = gun.bullets.ToString() + "/10";
    }
}
