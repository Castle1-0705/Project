using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region 인스펙터
    [Header("체력")]
    [SerializeField] private int _maxHp = 100;
    #endregion


    #region 내부 변수
    private int _hp;
    #endregion


    private void Awake()
    {
        _hp = _maxHp;
    }


    public void TakeDamage(int damage)
    {
        _hp -= damage;

        CPrint.Log($"Enemy Damage : {damage} / HP : {_hp}");

        if (_hp <= 0)
        {
            Die();
        }
    }


    private void Die()
    {
        CPrint.Success("Enemy Die");

        Destroy(gameObject);
    }
}