using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private Transform _posSpawner;
    [SerializeField] private GameObject _self;
    [SerializeField] private GameObject _prefab;
    [SerializeField] private int _intervalloSpawn = 3 ;
    /*[SerializeField]*/ private int _spawnCount = 0 ;
    [SerializeField] public int _maxSpawn = 7;

    [SerializeField] private float _timerKamicaze = 0f ;
    [SerializeField] private float _timerMax = 5.2f ;
    [SerializeField] private List<Color> _listaColor = new List<Color>();
    [SerializeField] private List<GameObject> _listaCubi = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        _timerKamicaze += Time.deltaTime;

        //Timer per l'autodistruzione
        if(_timerKamicaze>= _timerMax)
        {
            Debug.Log("Tempo massimo superato, mi distruggo!!");
            //Distrugge il gameobject
            try
            {
                var cubo = _listaCubi[0];
                _listaCubi[0].SetActive(false);
                Destroy(cubo);
            }
            catch (System.Exception)
            {
                
                throw;
            }
            finally
            {
                _timerKamicaze = 0;
            }
            //_self.SetActive(false);
            //Destroy(_self);
        }

        //Se si preme il tasto P
        if (Input.GetKeyDown(KeyCode.P))
        {
            //COndizione per verificare che non si sia superato il numero massimo di spawn e di tempo
            if (_spawnCount <= _maxSpawn && _timerKamicaze < _timerMax)
            {
                //I primi 3 oggetti instanziati saranno verdi, poi gialli
                if (_spawnCount < _intervalloSpawn)
                {
                    _spawnCount++;
                    var obj = Instantiate(_prefab, _posSpawner.position, quaternion.identity);
                    Renderer renderer = obj.GetComponent<Renderer>();

                    renderer.material.color = _listaColor[0];

                    Debug.Log($"Nuovo oggetto spawnato di colore {_listaColor[0].ToString()}");
                    _listaCubi.Add(obj);
                }

                else
                {
                    _spawnCount++;
                    var obj = Instantiate(_prefab, _posSpawner.position, quaternion.identity);
                    //var rendererObj = obj.GetComponent<Renderer>().material.color;
                    Renderer rendererObj = obj.GetComponent<Renderer>();
                    rendererObj.material.color = _listaColor[1];

                    Debug.Log($"Nuovo oggetto spawnato di colore {_listaColor[1]}");
                    _listaCubi.Add(obj);
                }
            }
            else
            {
                Debug.Log("Superato il limite di oggetti spawnabili, mi distruggo");
                Destroy(_self);
            }

        }
        Debug.Log($"Posizione asse Z: {_posSpawner.position.z}\nPosizione asse Y: {_posSpawner.position.y}\nPosizione asse X: {_posSpawner.position.x}");
    }
   void LateUpdate()
   {
      Debug.Log($"Counter degli spawn: {_spawnCount}\n");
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
