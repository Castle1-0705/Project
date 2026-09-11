using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    #region ¿ŒΩ∫∆Â≈Õ
    [Header("√—æÀ")]
    [SerializeField] private int _damage = 10;
    #endregion


    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(_damage);

            CPrint.Log($"Enemy Bullet Damage : {_damage}");

            Destroy(gameObject);
        }
    }
}