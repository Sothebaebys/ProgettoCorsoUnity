using UnityEngine;

public class PlayerMov : MonoBehaviour
{
    [SerializeField] private float _moveSp = 3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position +=  (Vector3.forward * _moveSp)* Time.deltaTime; 
        }

        if(Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.back * _moveSp* Time.deltaTime;
        }

        if(Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * _moveSp * Time.deltaTime;
        }

        if(Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * _moveSp * Time.deltaTime;
        }
    }
}
