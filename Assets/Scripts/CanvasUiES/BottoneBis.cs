using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BottoneBis : MonoBehaviour
{
    public TextMeshProUGUI testo;
    public Button bottonePiu;
    public Button bottoneMeno;

    [SerializeField] private int num = 0;


    void Start()
    {
        bottonePiu.onClick.AddListener(Aggiungi);
        bottoneMeno.onClick.AddListener(Sottrai);
    }


    void Update()
    {
        testo.text = num.ToString();
    }


    public void Aggiungi()
    {
        num += 1;
    }

    public void Sottrai()
    {
        num -= 1;
    }
}
