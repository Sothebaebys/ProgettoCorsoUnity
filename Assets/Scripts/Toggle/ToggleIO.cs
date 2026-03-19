using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToggleIO : MonoBehaviour
{
    public Toggle toggle;
    public GameObject mesh;
    public TextMeshProUGUI testo;


    void Start()
    {
        toggle.onValueChanged.AddListener(ObjectIO);
    }

    public void ObjectIO(bool isOn)
    {
        mesh.gameObject.SetActive(isOn);
        if (isOn)
        {
            testo.text = "Spegni";
        }
        else
        {
            testo.text = "Accendi";

        }
    }
}
