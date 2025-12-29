using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] private float _speed;
    
    void Update()
    {
        //transform.RotateAround(transform.position, transform.up, _speed * Time.deltaTime);
        transform.Rotate(0, _speed, 0);
    }
}
