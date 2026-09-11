using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    #region 인스펙터
    [Header("체력")]
    [SerializeField] private int _maxHp = 100;
    #endregion


    #region 내부 변수
    private int _hp;
    private bool _isDead = false;
    #endregion


    private void Awake()
    {
        _hp = _maxHp;

        CPrint.Log($"Player HP : {_hp}");
    }


    public void TakeDamage(int damage)
    {
        if (_isDead)
        {
            return;
        }

        _hp -= damage;

        CPrint.Log($"Player Damage : {damage} / HP : {_hp}");

        if (_hp <= 0)
        {
            _hp = 0;

            Die();
        }
    }


    private void Die()
    {
        _isDead = true;

        CPrint.Success("Player Die");

        Time.timeScale = 0.0f;
    }
}