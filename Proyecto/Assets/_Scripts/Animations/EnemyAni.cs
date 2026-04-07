using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAni : MonoBehaviour
{
    private Animator _animator;
    private bool _isDead = false;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayDeath()
    {
        if (_isDead) return;
        _isDead = true;

        _animator.SetBool("Die", true);
    }
}
