using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderVol : MonoBehaviour
{
    public TextMeshProUGUI testo;
    public Slider slider;


    void Start()
    {
        slider.onValueChanged.AddListener(VolumeToText);
    }

    void VolumeToText(float vol)
    {
        testo.text = vol.ToString("F2");
        AudioListener.volume=vol;
    }
}
