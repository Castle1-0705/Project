using UnityEngine;

public class Bullet : MonoBehaviour
{
    #region ¿ŒΩ∫∆Â≈Õ
    [Header("√—æÀ")]
    [SerializeField] private int _damage = 20;
    #endregion


    private void OnCollisionEnter(Collision collision)
    {
        Enemy enemy =
            collision.gameObject.GetComponentInParent<Enemy>();


        if (enemy != null)
        {
            enemy.TakeDamage(_damage);
        }


        Destroy(gameObject);
    }
}