using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLookYaw1 : MonoBehaviour
{
    public float sensibilidadX = 200f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadX * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }
}