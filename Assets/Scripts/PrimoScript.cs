using UnityEngine;

public class PrimoScript : MonoBehaviour
{
   void Awake()
   {
      Debug.Log("Primo risveglio");
   }

   void OnEnable()
   {
      Debug.Log("Oggetto attivato");
   }
   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
    {
        Debug.Log("Avvio programma..");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("FrameByFrame");
    }

   void FixedUpdate()
   {
      Debug.Log("A intervallo fisso");
   }

   void LateUpdate()
   {
      Debug.Log("by end of frame to end of frame");
   }

   void OnDisable()
   {
      Debug.Log("Disattivato");
   }

   void OnDestroy()
   {
      Debug.Log("Distrutto");
   }
}
