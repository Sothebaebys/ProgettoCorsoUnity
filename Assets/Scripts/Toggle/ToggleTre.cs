using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToggleTre : MonoBehaviour
{
    public GameObject mesh;
    public Toggle toggleIO;
    public TextMeshProUGUI testoIo;
    public Toggle toggleColore;
    public Button bottoneCol;
    public Toggle toggleLux;
    public GameObject luce;
    public TextMeshProUGUI testoLuce;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        toggleIO.onValueChanged.AddListener(OggettoIO);
        toggleColore.onValueChanged.AddListener(AttivaBottone);
        bottoneCol.onClick.AddListener(CambiaColore);
        toggleLux.onValueChanged.AddListener(DisattivaLuce);
    }

    void OggettoIO(bool isActive)
    {
        mesh.gameObject.SetActive(isActive);
        if (isActive)
        {
            testoIo.text = "Disattiva Obj";
            Debug.Log("Oggetto Attivato");
        }
        else
        {
            testoIo.text = "Attiva Obj";
            Debug.Log("Oggetto Disattivato");
        }
    }

    void AttivaBottone(bool attivo)
    {
        bottoneCol.gameObject.SetActive(attivo);
        Debug.Log($"Bottone attivo? {attivo}");
    }
    void CambiaColore()
    {
        Renderer renderer = mesh.GetComponent<Renderer>();
        renderer.material.color = Random.ColorHSV();
        Image rendererBtn = bottoneCol.GetComponent<Image>();
        rendererBtn.color = renderer.material.color;
        Debug.Log("CambioColoreSiiiiiii");
    }

    void DisattivaLuce(bool lux)
    {
        luce.gameObject.SetActive(lux);
        if (lux)
        {
            testoLuce.text = "Spegni luce";
            Debug.Log("luce disattivata");
        }
        else
        {
            testoLuce.text = "accendi luce";
            Debug.Log("luca attivata");
        }
    }
}
