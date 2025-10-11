using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float currentTime = 0f; //Tiempo restante.
    public float startingTime = 25f; //Tiempo de inicio.
    public Player p;
    public bool partidaTerminada, Vicotria, Derrota;
    public Transform padrePickups;

    public TMP_Text text;

    // Start is called before the first frame update
    void Start()
    {
        currentTime = startingTime; //El tiempo restante es el de inicio.
        partidaTerminada= false;
        Vicotria= false;
        Derrota= false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!partidaTerminada)
        {
            currentTime -= Time.deltaTime; //Restamos tiempo al contador

            Debug.Log(currentTime.ToString("0")); //Mostramos el tiempo restante por consola sin decimales.

            text.text = currentTime.ToString("0");

            if (p.count >= padrePickups.childCount && currentTime > 0) //Si hemos recogido los doce items y el tiempo es mayor que cero.
            {
                Vicotria = true;
                p.speed = 0.0f; //Paramos al jugador.
                Time.timeScale = 0; //Paramos el tiempo.
                partidaTerminada = true;
            }
            if (currentTime <= 0) //Si el tiempo llega a cero.
            {
                Derrota = true;


                p.speed = 0.0f;
                Time.timeScale = 0;
                partidaTerminada = true;
            }

        }

        if (Vicotria)
        {
            Debug.Log("¡HAS GANADO!"); //Gana.
        }
        if (Derrota)
        {
            Debug.Log("¡HAS PERDIDO!"); //Pierde.
        }

    }
}
