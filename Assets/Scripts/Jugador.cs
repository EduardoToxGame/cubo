using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Jugador : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 7f;
    private float movimientoX;
    private float movimientoZ;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("No hay Rigidbody en este objeto");
        }
    }

    void Update()
    {
        
        movimientoX = Input.GetAxis("Horizontal"); // ← →
        movimientoZ = Input.GetAxis("Vertical");   // ↑ ↓
    }

    void FixedUpdate()
    {
        
        Vector3 direccion = new Vector3(movimientoX * velocidad, rb.linearVelocity.y, movimientoZ * velocidad);
        rb.linearVelocity = direccion;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Moneda"))
        {
            Destroy(collision.gameObject);
        }
    }
}
