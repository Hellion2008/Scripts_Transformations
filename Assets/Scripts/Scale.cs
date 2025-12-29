using UnityEngine;

public class Scale : MonoBehaviour
{
    [SerializeField] private float _scale;
    
    void Update()
    {
        transform.localScale *= _scale;
    }
}
