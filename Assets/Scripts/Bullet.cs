using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Verificamos si la bala choca con un "Player" o "Walls"
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Walls"))
        {
            // Si colisiona, destruimos la bala en todos los clientes
            this.GetComponent<PhotonView>().RPC("DestroyBullet", RpcTarget.AllBuffered, this.GetComponent<PhotonView>().ViewID);
        }
    }

    [PunRPC]
    void DestroyBullet(int bulletViewID)
    {
        // Encontrar la bala usando el ViewID y destruirla
        PhotonView bulletPhotonView = PhotonView.Find(bulletViewID);
        if (bulletPhotonView != null)
        {
            Destroy(bulletPhotonView.gameObject);
        }
    }
}
