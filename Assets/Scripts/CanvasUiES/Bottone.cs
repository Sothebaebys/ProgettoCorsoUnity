using UnityEngine;
using UnityEngine.UI;

public class Bottone : MonoBehaviour
{
    [SerializeField] private bool _isOn = false;
    public Button bottoneLog;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bottoneLog.onClick.AddListener(SwitchBol);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchBol()
    {
        if (_isOn)
        {
            Debug.Log("Pulsante attivato, lo stacco");
            _isOn=false;
        }
        else
        {
            Debug.Log("Pulsante disattivato, lo attacco");
            _isOn = true;
        }
    }
}
