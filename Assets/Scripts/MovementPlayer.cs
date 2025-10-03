using Photon.Pun;
using UnityEngine;

public class MovementPlayer : MonoBehaviourPunCallbacks
{
    public float velocidad = 5f;

    

    void Awake()
    {
        
    }

    void Update()
    {
        if (photonView.IsMine)
        {            
            float movimientoHorizontal = Input.GetAxis("Horizontal");
            float movimientoVertical = Input.GetAxis("Vertical");
            
            Vector2 movimiento = new Vector2(movimientoHorizontal, movimientoVertical);
           
            if (Mathf.Abs(movimiento.x) > Mathf.Abs(movimiento.y))
            {
                movimiento.y = 0;
            }
            else
            {
                movimiento.x = 0;
            }
            
            if (movimiento.x > 0) // Derecha
            {
                transform.rotation = Quaternion.Euler(0, 0, -90f);
            }
            else if (movimiento.x < 0) // Izquierda
            {
                transform.rotation = Quaternion.Euler(0, 0, 90f);
            }
            else if (movimiento.y > 0) // Arriba
            {
                transform.rotation = Quaternion.Euler(0, 0, 0f);
            }
            else if (movimiento.y < 0) // Abajo
            {
                transform.rotation = Quaternion.Euler(0, 0, 180f);
            }

            // Movemos al objeto
            transform.Translate(movimiento * velocidad * Time.deltaTime, Space.World);
        }
    }
}

