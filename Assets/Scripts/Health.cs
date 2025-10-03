using UnityEngine.UI;
using System.Collections;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviourPunCallbacks
{
    public int maxLives = 3; // Maximo de vidas
    public int currentLives; // Vidas actuales
    public Image[] lifeImages; // Array de imagenes que representan las vidas en el Canvas

    void Start()
    {
        if (photonView.IsMine)
        {
            currentLives = maxLives; 
            UpdateLifeUI(); 
        }
    }

    public void TakeDamage()
    {
        if (photonView.IsMine)
        {
            photonView.RPC("RPC_TakeDamage", RpcTarget.AllBuffered);
        }
    }

    [PunRPC]
    public void RPC_TakeDamage()
    {
        if (currentLives > 0)
        {
            currentLives--; 
            UpdateLifeUI(); 
        }

        if (currentLives <= 0)
        {
            HandlePlayerDeath(); 
        }
    }

    void UpdateLifeUI()
    {
        if (photonView.IsMine)
        {
            for (int i = 0; i < lifeImages.Length; i++)
            {
                lifeImages[i].enabled = i < currentLives;
            }
        }
    }

    void HandlePlayerDeath()
    {
        if (photonView.IsMine)
        {            
            PhotonNetwork.Destroy(gameObject);
            
            if (PhotonNetwork.IsMasterClient)
            {
                // Verificacion del ganador
                FindObjectOfType<WinVerification>().VerifyWinner();
                StartCoroutine(GoToGameOverScene()); // Luego cambiamos de escena
            }
        }
    }

    IEnumerator GoToGameOverScene()
    {
        FindObjectOfType<WinVerification>().VerifyWinner();
        yield return new WaitForSeconds(2f); 
        PhotonNetwork.LoadLevel("GameOver"); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (photonView.IsMine && other.CompareTag("Bullet"))
        {
            photonView.RPC("RPC_TakeDamage", RpcTarget.AllBuffered);
        }
    }
}




