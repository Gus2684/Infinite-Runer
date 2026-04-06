using UnityEngine;

public class Camara : MonoBehaviour
{
    public Transform Huevo;
    Vector3 offset;

    private void Start()
    {
        offset = transform.position - Huevo.position;
    }
     void LateUpdate()
    {
        Vector3 targetPos = Huevo.position + offset;
        targetPos.x = 0;
        transform.position = targetPos;
    }
}
