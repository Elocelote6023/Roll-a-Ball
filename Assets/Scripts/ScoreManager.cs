using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int retrievedHighScore, newHighScore;
    public GameManager gm;

    public TMP_Text text;

    private void Awake()
    {
        retrievedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("Record Anterior: " + retrievedHighScore);
    }

    private void Update()
    {
        if (gm.partidaTerminada)
        {
            if (gm.Vicotria == true)
            {
                if (retrievedHighScore < Mathf.FloorToInt(gm.currentTime))
                {
                    newHighScore = Mathf.FloorToInt(gm.currentTime); // Conversión explícita a int
                    PlayerPrefs.SetInt("HighScore", newHighScore);
                    PlayerPrefs.Save();
                    Debug.Log("Record: " + newHighScore);

                    text.text = ("¡HAS GANADO!\nPuntuación: " + gm.currentTime.ToString("0") + "\nRecord: " + newHighScore);

                }
                else
                {
                    Debug.Log("Record: " + retrievedHighScore);
                    text.text = ("¡HAS GANADO!\nPuntuación: " + gm.currentTime.ToString("0") + "\nRecord: " + retrievedHighScore);

                }
            }
            if (gm.Derrota == true)
            {
                text.text = "¡HAS PERDIDO!\nRecord Anterior: " + retrievedHighScore;
            }

            Debug.Log("Puntuación actual: " + gm.currentTime.ToString("0"));

        }
    }

}
