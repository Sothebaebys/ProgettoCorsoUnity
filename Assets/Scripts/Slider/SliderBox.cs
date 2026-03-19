using UnityEngine;
using UnityEngine.UI;

public class SliderBox : MonoBehaviour
{
    public GameObject cubo;
    public Button bottoneReset;
    public Button bottoneIO;
    
    public bool isActive= false;

    public Slider slider;
    public Slider sliderZ;
    public Slider sliderX;
    public Slider sliderY;

    void Start()
    {
        bottoneReset.onClick.AddListener(ResetScala);
        bottoneIO.onClick.AddListener(AttivaSlider);

        slider.onValueChanged.AddListener(CambiaScala);

        sliderX.onValueChanged.AddListener(CambiaScalaX);
        sliderY.onValueChanged.AddListener(CambiaScalaY);
        sliderZ.onValueChanged.AddListener(CambiaScalaZ);
    }

    void ResetScala()
    {
        cubo.transform.localScale = new Vector3(1,1,1);
    }

    void AttivaSlider()
    {
        isActive = !isActive;
        slider.gameObject.SetActive(isActive);

        sliderX.gameObject.SetActive(isActive);
        sliderY.gameObject.SetActive(isActive);
        sliderZ.gameObject.SetActive(isActive);
    }

    void CambiaScala(float scala)
    {
        cubo.transform.localScale = new Vector3(scala,scala,scala);

    }

    void CambiaScalaX(float scala)
    {
        cubo.transform.localScale = new Vector3(scala, cubo.transform.localScale.y, cubo.transform.localScale.z);

    }
    void CambiaScalaY(float scala)
    {
        cubo.transform.localScale = new Vector3(cubo.transform.localScale.x, scala, cubo.transform.localScale.z);
    }

    void CambiaScalaZ(float scala)
    {
        cubo.transform.localScale = new Vector3(cubo.transform.localScale.x, cubo.transform.localScale.y, scala);
    }
}
