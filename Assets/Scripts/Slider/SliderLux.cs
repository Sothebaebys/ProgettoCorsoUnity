using UnityEngine;
using UnityEngine.UI;

public class SliderLux : MonoBehaviour
{
public Slider slider;
public Light luce;
    void Start()
    {
        slider.onValueChanged.AddListener(AggiornaLuce);
    }

    void AggiornaLuce(float val)
    {
        luce.intensity= val;
    }
}
