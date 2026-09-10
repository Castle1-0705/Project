using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPlayerController : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Animator _animator;

    [Header("카메라")]
    [SerializeField] private Transform _cameraTr;

    [Header("방향 보정")]
    [SerializeField] private float _cameraAngleOffset = -30.0f;

    [Header("이동")]
    [SerializeField] private float _walkSpeed = 5.0f;
    [SerializeField] private float _runMultiplier = 1.8f;
    [SerializeField] private float _rotateSpeed = 15.0f;

    [Header("중력")]
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private float _groundStick = -2.0f;
    #endregion

    #region 내부 변수
    private float _verticalVel;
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

        if (_cameraTr == null && Camera.main != null)
        {
            _cameraTr = Camera.main.transform;
        }

        if (_controller == null)
        {
            CPrint.Error("Player CharacterController 참조 누락");

            enabled = false;
            return;
        }

        if (_animator == null)
        {
            CPrint.Warn("Player Animator 참조 누락");
        }

        if (_cameraTr == null)
        {
            CPrint.Warn("Player Camera 참조 누락");
        }
    }

    private void Update()
    {
        // 입력
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(h, 0.0f, v);

        // 대각선 이동 속도 보정
        if (input.magnitude > 1.0f)
        {
            input.Normalize();
        }

        // 이동 애니메이션
        if (_animator != null)
        {
            _animator.SetFloat("fSpeed", input.magnitude);
        }

        // 카메라 기준 이동 방향
        Vector3 moveDir = BuildMoveDirection(input);

        // 달리기
        bool isRunKey = Input.GetKey(KeyCode.LeftShift);

        float speed = _walkSpeed;

        if (isRunKey)
        {
            speed *= _runMultiplier;
        }

        // 중력
        TickGravity();

        // 최종 이동 속도
        Vector3 velocity = moveDir * speed;
        velocity.y = _verticalVel;

        _controller.Move(velocity * Time.deltaTime);


        // 이동 방향 회전
        TickRotate();
    }


    private Vector3 BuildMoveDirection(Vector3 input)
    {
        // 카메라가 없으면 월드 좌표 기준
        if (_cameraTr == null)
        {
            return input.normalized;
        }

        // 카메라의 앞 / 오른쪽 방향을 바닥 평면으로 투영
        Vector3 camForward =
            Vector3.ProjectOnPlane(_cameraTr.forward, Vector3.up).normalized;

        Vector3 camRight =
            Vector3.ProjectOnPlane(_cameraTr.right, Vector3.up).normalized;


        // 카메라 기준으로 이동 방향 합성
        Vector3 moveDir =
            camForward * input.z +
            camRight * input.x;

        return moveDir.normalized;
    }


    private void TickGravity()
    {
        if (_controller.isGrounded)
        {
            if (_verticalVel < 0.0f)
            {
                _verticalVel = _groundStick;
            }
        }
        else
        {
            _verticalVel += _gravity * Time.deltaTime;
        }
    }


    private void TickRotate()
    {
        if (_cameraTr == null)
        {
            return;
        }

        Vector3 lookDirection =
            Vector3.ProjectOnPlane(_cameraTr.forward, Vector3.up);

        if (lookDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        lookDirection.Normalize();

        Quaternion cameraOffset =
            Quaternion.Euler(0.0f, -_cameraAngleOffset, 0.0f);

        lookDirection = cameraOffset * lookDirection;

        Quaternion targetRot =
            Quaternion.LookRotation(lookDirection, Vector3.up);

        transform.rotation = Quaternion.Slerp
        (
            transform.rotation,
            targetRot,
            _rotateSpeed * Time.deltaTime
        );
    }
}