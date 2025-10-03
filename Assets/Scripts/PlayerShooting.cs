using Photon.Pun;
using UnityEngine;

public class PlayerShooting : MonoBehaviourPunCallbacks
{
    public GameObject bulletPrefab; // Prefab de la bala
    public Transform aimTarget;     // Objeto vacío usado como mira y punto de direccion
    public float bulletSpeed = 10f; // Velocidad de la bala
    public float fireCooldown = 3f; // Tiempo de espera entre disparos
    private float lastFireTime = 0f;

    void Update()
    {
        if (photonView.IsMine)
        {            
            if (Input.GetButtonDown("Fire1") && Time.time - lastFireTime > fireCooldown)
            {
                lastFireTime = Time.time; 
                Shoot();
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && aimTarget != null)
        {
            // Llamar al RPC para todos los clientes para disparar la bala
            this.GetComponent<PhotonView>().RPC("FireBullet", RpcTarget.AllBuffered, aimTarget.position, aimTarget.rotation);
        }
    }

    [PunRPC]
    void FireBullet(Vector3 spawnPosition, Quaternion spawnRotation)
    {       
        GameObject bullet = PhotonNetwork.Instantiate(bulletPrefab.name, spawnPosition, spawnRotation);
        
        Vector2 direction = (aimTarget.position - transform.position).normalized;
        
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = direction * bulletSpeed;
        }
        
        Destroy(bullet, 2f);  
    }
}


