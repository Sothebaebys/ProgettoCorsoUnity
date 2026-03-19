using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DropDownBis : MonoBehaviour
{
    public TMP_Text testo ;
    public TMP_Dropdown dropdown;
    public List<string> listaOpz = new List<string> {"Facile","Medio","Difficile"}; 

    void Start()
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(listaOpz);
        dropdown.onValueChanged.AddListener(Cambio);
    }

    public void Cambio(int i)
    {
        switch (i)
        {
            case 0:
            testo.text = $"Difficoltà: Facile.";
                break;
            case 1:
            testo.text = $"Difficoltà: Media.";
                break;
            case 2:
            testo.text = $"Difficoltà: Difficile.";
                break;
            default:
                break;
    }
    }
}
