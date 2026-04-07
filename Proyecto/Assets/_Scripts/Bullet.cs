using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D _rb;
    public float speed;
    [HideInInspector] public int bulletType = 0; // 0 = daño, 1 = cambiar color

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable(){
        _rb.velocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision){
        if (collision.CompareTag("Enemy")){
            if (bulletType == 0)
            {
                Destroy(collision.gameObject);
            }
            else
            {
                SpriteRenderer sr = collision.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.color = new Color(Random.value, Random.value, Random.value);
            }
            Destroy(gameObject);
        }
        if (collision.CompareTag("Grid")){
            Destroy(gameObject);
        }
    }
}
