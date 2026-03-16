using TMPro;
//using Unity.VisualScripting;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _timer = 0.00f ;
    [SerializeField] private bool _isRunning = false;
    [SerializeField] private TextMeshProUGUI _testo;
    [SerializeField] private TextMeshProUGUI _testoBottone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (_isRunning)
            {
                _isRunning = false;
                _timer = 0;
                _testoBottone.text = "Attiva";
            }
            else
            {
                _isRunning = true;
                _testoBottone.text = "Interrompi";
            }
        }

        if (_isRunning)
        {
            _timer += Time.deltaTime;
        }
        string testoNum = _timer.ToString("f2");
        string[] Nums = testoNum.Split(".");
        
        _testo.text = $" {Nums[0]} : {Nums[1]} ";
    }

    public void PremiBottone()
    {
        if (_isRunning == true)
        {
            _isRunning = false;
            _testoBottone.text = "Attiva";
        }
        else
        {
            _isRunning = true;
            _testoBottone.text = "Interrompi";
        }
    }
}
