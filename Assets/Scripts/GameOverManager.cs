using Photon.Pun;
using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public GameObject winPlayer1Image; // Imagen para el Player 1
    public GameObject winPlayer2Image; // Imagen para el Player 2

    void Start()
    {
        // Desactivar ambas imagenes al inicio
        winPlayer1Image.SetActive(false);
        winPlayer2Image.SetActive(false);

        
        WinVerification winVerification = FindObjectOfType<WinVerification>();

        if (winVerification != null)
        {
            // Determina el ganador
            int winnerPlayerId = winVerification.WinnerPlayerID;

            
            if (winnerPlayerId == 1)
            {
                winPlayer1Image.SetActive(true);
            }
            else if (winnerPlayerId == 2)
            {
                winPlayer2Image.SetActive(true);
            }
        }
    }
}



