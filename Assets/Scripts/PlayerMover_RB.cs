using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover_RB : MonoBehaviour
{
    public float velocidad = 6f;
    public float fuerzaSalto = 5f;
    public LayerMask capaSuelo;
    public float distanciaChequeoSuelo = 1.1f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 dirPlanar = (transform.right * h + transform.forward * v).normalized;
        Vector3 destino = rb.position + dirPlanar * velocidad * Time.fixedDeltaTime;
        rb.MovePosition(destino);

        // salto con raycast
        bool enSuelo = Physics.Raycast(transform.position, Vector3.down, distanciaChequeoSuelo, capaSuelo);
        if (enSuelo && Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.VelocityChange);
        }
    }
}
