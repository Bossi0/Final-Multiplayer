using UnityEngine;
using Photon.Pun;

public class WinVerification : MonoBehaviourPun
{
    public int WinnerPlayerID = 0;

    void Awake()
    {
        // Mantener el objeto entre escenas
        DontDestroyOnLoad(gameObject);
    }

    public void VerifyWinner()
    {
        if (PhotonNetwork.PlayerList.Length == 1) // Si solo queda un jugador en la partida
        {
            WinnerPlayerID = PhotonNetwork.LocalPlayer.ActorNumber;
            Debug.Log("Winner Player ID: " + WinnerPlayerID);
        }
    }
}







