using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private Vector3 _movement;
  
    void Update()
    {
        transform.Translate(_movement);
    }
}
