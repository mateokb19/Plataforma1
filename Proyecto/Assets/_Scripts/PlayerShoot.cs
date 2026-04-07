using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bullet;
    public Transform startPos;

    public int maxShots = 3;
    private int currentShots = 0;
    private int bulletType = 0; // 0 = daño, 1 = cambiar color

    public bool NeedsAmmo(){
        return currentShots > 0;
    }

    public void Reload(){
        currentShots = 0;
    }

    void Update(){
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            bulletType = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            bulletType = 1;
    }

    public void Shoot(InputAction.CallbackContext context){
        if(context.started && currentShots < maxShots){
            GameObject bulletClone = Instantiate(bullet, startPos.position, startPos.rotation);
            Bullet b = bulletClone.GetComponent<Bullet>();
            b.bulletType = bulletType;

            SpriteRenderer sr = bulletClone.GetComponent<SpriteRenderer>();
            if (sr != null && bulletType == 1)
                sr.color = new Color(0.6f, 0.2f, 0.8f);

            Destroy(bulletClone, 1);

            currentShots++;
        }
    }
}
