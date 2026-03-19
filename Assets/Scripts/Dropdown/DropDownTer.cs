using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropDownTer : MonoBehaviour
{
    public TMP_Dropdown dropD;
    public GameObject img;
    public List<string> listaP = new List<string> (){"Scegli:","Pippo","Pippo","Pippo"};
    public Sprite img1;
    public Sprite img2;
    public Sprite img3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dropD.ClearOptions();
        dropD.AddOptions(listaP);
        dropD.onValueChanged.AddListener(CambiaPers);
    }

    void CambiaPers(int i)
    {
        Image mesh = img.GetComponent<Image>();

        switch (i)
        {
            case 1:
            mesh.sprite = img1;
                break;
            case 2:
            mesh.sprite = img2;    
            break;
            case 3:
            mesh.sprite = img3;
                break;
            default:
                break;
        }
    }
}
