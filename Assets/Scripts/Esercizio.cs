using UnityEngine;

public class Esercizio : MonoBehaviour
{
    [SerializeField] private Vector3 _direzione = new Vector3();
    //[SerializeField] private Vector3 _spawnPos;
    [SerializeField] private GameObject _prefab;
    [SerializeField] private GameObject _spawnPos;
    [SerializeField] private float _movSpeedLat = 3;
    [SerializeField] private float _movSpeedFront = 3;

   void Awake()
   {
      Debug.Log("Awake!");
   }
   void OnEnable()
   {
      Debug.Log("Enabled!");
   }
   void Start()
    {
        Debug.Log("Start!");
    }

    void Update()
    {
        Debug.Log($"Update!\nLocal pos {transform.localPosition}\nGlobal pos {transform.position}");

        if(Input.GetKey(KeyCode.W))
        {
            _direzione += Vector3.forward * _movSpeedFront * Time.deltaTime;

        }
        if(Input.GetKey(KeyCode.S))
        {
            _direzione += Vector3.back * _movSpeedFront * Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.A))
        {
            _direzione += Vector3.left * _movSpeedLat * Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.D))
        {
            _direzione += Vector3.right * _movSpeedLat * Time.deltaTime;
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            var obj = Instantiate(_prefab,_spawnPos.transform.position,Quaternion.identity);

            Renderer objRenderer = obj.GetComponent<Renderer>();
            objRenderer.material.color = Random.ColorHSV();
        }

    }



   void FixedUpdate()
   {
      transform.position = _direzione;
      Debug.Log("Fixed update!");
   }

   void OnDisable()
   {
      Debug.Log("Disabilitato");
   }
   void OnDestroy()
   {
      Debug.Log("Distrutto!");
   }
}
