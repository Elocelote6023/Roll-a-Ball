using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player; //Objeto del jugador
    private Vector3 offset; //Desfase
    void Start()
    {
        //El desfase es la distancia vectorial de la posición del jugador respecto a la cámara.
        offset = transform.position - player.transform.position;
    }
    void LateUpdate() // Utilizamos LateUpdate para la animación.
    {
        //La posición de la cámara es la mitad de la del jugador mas el desfase.
        transform.position = player.transform.position / 2f + offset;
        //Si no lo dividimos para dos la cámara estará encima del jugador.
    }
}
