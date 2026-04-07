using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinAnimations : MonoBehaviour
{
    public Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        TriggerAnim();
        
    }

    public void TriggerAnim(){

    if(Input.GetKeyDown(KeyCode.Space)){
        anim.SetTrigger("Active");
    }


    }
}
