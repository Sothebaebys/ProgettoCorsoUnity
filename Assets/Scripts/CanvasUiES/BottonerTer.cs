using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BottonerTer : MonoBehaviour
{
    public GameObject testoAcc;
    public Button bottoneFinestra;
    public GameObject bottoneWdw;
    public Button accetta;
    public GameObject bottoneAcc;
    public Button annulla;
    public GameObject bottoneAnn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bottoneFinestra.onClick.AddListener(AttivaScelte);
        accetta.onClick.AddListener(AttivaScelte);
        annulla.onClick.AddListener(AttivaScelte);

    }


    public void AttivaScelte()
    {
        if (bottoneFinestra.IsActive())
        {
            testoAcc.SetActive(false);
            bottoneAcc.SetActive(true);
            bottoneAnn.SetActive(true);
            accetta.interactable = true;
            annulla.interactable = true;
            bottoneFinestra.interactable = false;
            bottoneWdw.SetActive(false);
        }
        else
        {

            accetta.interactable = false;
            annulla.interactable = false;
            bottoneAcc.SetActive(false);
            bottoneAnn.SetActive(false);
            bottoneFinestra.interactable = true;
            bottoneWdw.SetActive(true);

        }
    }
}
