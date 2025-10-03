using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatePlayer : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject player1Prefab;
    [SerializeField] private GameObject player2Prefab;

    void Start()
    {
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogError("No estás conectado a Photon.");
            return;
        }
        
        GameObject selectedPrefab;
        Vector3 spawnPosition;

        if (PhotonNetwork.CurrentRoom.PlayerCount == 1) // Host (Primer jugador)
        {
            selectedPrefab = player1Prefab;
            spawnPosition = new Vector3(-9.38f, -0.01f, 0f);
        }
        else if (PhotonNetwork.CurrentRoom.PlayerCount == 2) // Segundo jugador
        {
            selectedPrefab = player2Prefab;
            spawnPosition = new Vector3(9.46f, -0.022f, 0f);
        }
        else
        {
            Debug.LogError("Más jugadores de los esperados.");
            return;
        }

        // Instanciar el jugador seleccionado
        PhotonNetwork.Instantiate(selectedPrefab.name, spawnPosition, Quaternion.identity);
        Debug.Log($"Jugador instanciado: {selectedPrefab.name} en posición {spawnPosition}");
    }

}

    
   

