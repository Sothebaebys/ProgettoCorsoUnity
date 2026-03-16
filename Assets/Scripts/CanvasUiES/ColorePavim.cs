//using System;
using System.Collections.Generic;
using UnityEngine;

public class ColorePavim : MonoBehaviour
{
    [SerializeField] private GameObject _self;
    //[SerializeField] private List<Color> _listaColori = new List<Color>();
    //[SerializeField] private int _lunghezzaLista;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // _lunghezzaLista = _listaColori.Count ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   void OnCollisionEnter(Collision collision)
   {
      Renderer colorObj = _self.GetComponent<Renderer>();
      colorObj.material.color = Random.ColorHSV(0f, 1f);
   }
}
