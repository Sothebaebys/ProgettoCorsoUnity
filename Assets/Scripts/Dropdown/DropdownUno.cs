using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropdownUno : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public GameObject img;
    public List<String> listaopz = new List<string>(){"rosso","giallo","blu"};


    void Start()
    {

        dropdown.ClearOptions();
        dropdown.AddOptions(listaopz);
        dropdown.onValueChanged.AddListener(CambioCol);
    }


    void CambioCol(int i)
    {
        Image image = img.GetComponent<Image>();

        switch (i)
        {
            case 0:
            image.color = Color.red;
                break;
            case 1:
            image.color = Color.yellow;
                break;
            case 2:
            image.color = Color.blue;
                break;
            default:
        
                break;
        }
        
        
    }
}
