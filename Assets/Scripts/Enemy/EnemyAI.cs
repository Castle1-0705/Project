using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private Transform _target;
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;

    [Header("이동")]
    [SerializeField] private float _moveSpeed = 2.5f;
    [SerializeField] private float _rotateSpeed = 8.0f;
    [SerializeField] private float _chaseDistance = 15.0f;

    [Header("공격")]
    [SerializeField] private float _attackDistance = 8.0f;
    [SerializeField] private float _attackDelay = 1.5f;
    [SerializeField] private float _bulletPower = 700.0f;
    #endregion


    #region 내부 변수
    private float _attackTimer = 0.0f;
    #endregion


    private void Reset()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponentInChildren<Animator>();
    }


    private void Awake()
    {
        if (_controller == null)
        {
            _controller = GetComponent<CharacterController>();
        }

        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }


        if (_controller == null)
        {
            CPrint.Error("Enemy CharacterController 참조 누락");

            enabled = false;
            return;
        }

        if (_target == null)
        {
            CPrint.Warn("Enemy Target 참조 누락");
        }

        if (_animator == null)
        {
            CPrint.Warn("Enemy Animator 참조 누락");
        }

        if (_firePoint == null)
        {
            CPrint.Warn("Enemy FirePoint 참조 누락");
        }

        if (_bulletPrefab == null)
        {
            CPrint.Warn("Enemy Bullet Prefab 참조 누락");
        }
    }


    private void Update()
    {
        if (_target == null)
        {
            return;
        }


        if (_attackTimer > 0.0f)
        {
            _attackTimer -= Time.deltaTime;
        }


        float distance = Vector3.Distance
        (
            transform.position,
            _target.position
        );


        // 플레이어가 너무 멀리 있음
        if (distance > _chaseDistance)
        {
            SetMoveAnimation(0.0f);

            return;
        }


        // 사격 거리
        if (distance <= _attackDistance)
        {
            SetMoveAnimation(0.0f);

            LookTarget();
            Attack();

            return;
        }


        // 플레이어 추적
        MoveTarget();
    }


    private void MoveTarget()
    {
        Vector3 direction =
            _target.position - transform.position;

        direction.y = 0.0f;


        if (direction.magnitude < 0.01f)
        {
            return;
        }


        direction.Normalize();


        _controller.Move
        (
            direction *
            _moveSpeed *
            Time.deltaTime
        );


        Quaternion targetRot =
            Quaternion.LookRotation(direction);


        transform.rotation = Quaternion.Slerp
        (
            transform.rotation,
            targetRot,
            _rotateSpeed * Time.deltaTime
        );


        SetMoveAnimation(1.0f);
    }


    private void LookTarget()
    {
        Vector3 direction =
            _target.position - transform.position;

        direction.y = 0.0f;


        if (direction.magnitude < 0.01f)
        {
            return;
        }


        direction.Normalize();


        Quaternion targetRot =
            Quaternion.LookRotation(direction);


        transform.rotation = Quaternion.Slerp
        (
            transform.rotation,
            targetRot,
            _rotateSpeed * Time.deltaTime
        );
    }


    private void Attack()
    {
        if (_attackTimer > 0.0f)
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


        // 플레이어 몸 쪽을 조준
        Vector3 targetPosition = _target.position;
        targetPosition.y += 1.0f;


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
            CPrint.Warn("Enemy Bullet Rigidbody 참조 누락");

            Destroy(bullet);
            return;
        }


        rb.AddForce
        (
            shootDirection * _bulletPower
        );


        Destroy(bullet, 5.0f);


        CPrint.Log("Enemy Shoot");


        _attackTimer = _attackDelay;
    }


    private void SetMoveAnimation(float speed)
    {
        if (_animator == null)
        {
            return;
        }

        _animator.SetFloat("fSpeed", speed);
    }
}