using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Animator _animator;

    [Header("발사")]
    [SerializeField] private float _bulletPower = 700.0f;
    [SerializeField] private float _maxDistance = 100.0f;

    [Header("조준")]
    [SerializeField] private LayerMask _aimLayerMask;
    #endregion


    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }


        if (_camera == null)
        {
            CPrint.Warn("PlayerShoot Camera 참조 누락");
        }

        if (_firePoint == null)
        {
            CPrint.Warn("PlayerShoot FirePoint 참조 누락");
        }

        if (_bulletPrefab == null)
        {
            CPrint.Warn("PlayerShoot Bullet Prefab 참조 누락");
        }
    }


    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }


    private void Fire()
    {
        if (_camera == null)
        {
            return;
        }

        if (_firePoint == null)
        {
            return;
        }

        if (_bulletPrefab == null)
        {
            return;
        }


        if (_animator != null)
        {
            _animator.SetTrigger("tShoot");
        }


        Ray ray = _camera.ViewportPointToRay
        (
            new Vector3(0.5f, 0.5f, 0.0f)
        );


        RaycastHit hit;
        Vector3 targetPosition;


        if (Physics.Raycast
            (
                ray,
                out hit,
                _maxDistance,
                _aimLayerMask
            ))
        {
            targetPosition = hit.point;
        }
        else
        {
            targetPosition =
                ray.origin +
                ray.direction * _maxDistance;
        }


        Vector3 shootDirection =
            targetPosition - _firePoint.position;


        if (shootDirection.magnitude < 0.01f)
        {
            return;
        }


        shootDirection.Normalize();


        GameObject bullet = Instantiate
        (
            _bulletPrefab,
            _firePoint.position,
            Quaternion.LookRotation(shootDirection)
        );


        Rigidbody rb =
            bullet.GetComponent<Rigidbody>();


        if (rb == null)
        {
            CPrint.Warn("Bullet Rigidbody 참조 누락");

            Destroy(bullet);
            return;
        }


        rb.AddForce
        (
            shootDirection * _bulletPower
        );


        Destroy(bullet, 5.0f);
    }
}