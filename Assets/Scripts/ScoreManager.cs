using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int retrievedHighScore, newHighScore;
    public GameManager gm;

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
                if (retrievedHighScore < gm.currentTime)
                {
                    newHighScore = (int)gm.currentTime; // Conversión explícita a int
                    PlayerPrefs.SetInt("HighScore", newHighScore);
                    PlayerPrefs.Save();
                    Debug.Log("Record: " + newHighScore);

                }
                else
                {
                    Debug.Log("Record: " + retrievedHighScore);
                }
            }
            if (gm.Derrota == true)
            {
                Debug.Log("Record: " + retrievedHighScore);
            }

            Debug.Log("Puntuación actual: " + gm.currentTime.ToString("0"));

        }
    }

}
