using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 1; //Velocidad.
    private float moveHorizontal, moveVertical; //Input del eje.
    private Rigidbody rb; //Componente Rigidbody
    public int count; //Cuenta de puntuación.

    void Start()
    {
        rb = GetComponent<Rigidbody>(); //Obtenemos el componente Rigidbody del objeto que lleva el script.
        count = 0; //La cuenta de objetos comienza en 0.

    }
    void FixedUpdate()
    {
        moveHorizontal = Input.GetAxis("Horizontal");
        moveVertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        rb.AddForce(movement * speed);
    }
    void OnTriggerEnter(Collider other) //Al entrar en contacto con un trigger.
    {
        if (other.gameObject.CompareTag("Pick up")) //¿Lleva el objeto con el que hemos chocado la tag x?
        {
            other.gameObject.SetActive(false); //Desactivamos el objeto pues es mejor que destruirlo.
            count += 1; //Sumamos uno al contador de puntuación.
            Debug.Log("Puntuación: " + count.ToString()); //Mostramos puntuación.
        }
    }
}
