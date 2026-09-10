using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private float _bulletPower = 1500.0f;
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

        CPrint.CheckNull(_camera, "PlayerShoot Camera 참조 누락");
        CPrint.CheckNull(_firePoint, "PlayerShoot FirePoint 참조 누락");
        CPrint.CheckNull(_bulletPrefab, "PlayerShoot Bullet Prefab 참조 누락");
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
            CPrint.Once
            (
                "ShootCameraNull",
                "Camera가 없어 발사할 수 없습니다."
            );

            return;
        }


        if (_firePoint == null)
        {
            CPrint.Once
            (
                "ShootFirePointNull",
                "FirePoint가 없어 발사할 수 없습니다."
            );

            return;
        }


        if (_bulletPrefab == null)
        {
            CPrint.Once
            (
                "ShootBulletNull",
                "Bullet Prefab이 없어 발사할 수 없습니다."
            );

            return;
        }

        // 발사 애니메이션
        if (_animator != null)
        {
            _animator.SetTrigger("tShoot");
        }


        // 화면 중앙 Crosshair 기준 Ray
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


        // FirePoint에서 Crosshair 목표 위치까지 방향 계산
        Vector3 shootDirection =
            targetPosition - _firePoint.position;


        if (shootDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }


        shootDirection.Normalize();


        GameObject bullet = Instantiate
        (
            _bulletPrefab,
            _firePoint.position,
            Quaternion.LookRotation
            (
                shootDirection,
                Vector3.up
            )
        );


        Rigidbody rb = bullet.GetComponent<Rigidbody>();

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