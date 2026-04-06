using UnityEngine;

public class Huevo : MonoBehaviour
{
    public float velocidad = 5;
    public Rigidbody rb; 
    public float horizontalSpeed = 2f;

    float horizontalInput;
    private void FixedUpdate()
    {
        Vector3 movimiento = transform.forward * velocidad * Time.fixedDeltaTime;
        Vector3 movhorizontal = transform.right * horizontalInput * velocidad * Time.fixedDeltaTime * horizontalSpeed;
        rb.MovePosition(rb.position + movhorizontal + movimiento);
    }
    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
    }
}
