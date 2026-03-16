//using Unity.Mathematics;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefabToSpawn;
    [SerializeField] private Vector3 _spawnPos = new Vector3();

   void Update()
   {
        if (Input.GetKeyDown(KeyCode.P))
        {
            /*GameObject*/ var obj = Instantiate(_prefabToSpawn,_spawnPos,Quaternion.identity);
            /* var*/ Renderer objRenderer = obj.GetComponent<Renderer>();
            objRenderer.material.color = new Color(0.5f, 0.1f,0.2f, 1);
            objRenderer.material.color = Random.ColorHSV();
        }

   }






}
