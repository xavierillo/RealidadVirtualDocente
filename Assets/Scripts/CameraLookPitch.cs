using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraLookPitch : MonoBehaviour
{
    public float sensibilidadY = 200f;
    public float minPitch = -60f;
    public float maxPitch = 60f;
    private float rotacionX = 0f;

    void Update()
    {
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadY * Time.deltaTime;
        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, minPitch, maxPitch);
        transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
    }
}
