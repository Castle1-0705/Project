using UnityEngine;

public class CPlayerController : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Animator _animator;

    [Header("카메라")]
    [SerializeField] private Transform _cameraTr;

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

        if (input.magnitude > 1.0f)
        {
            input.Normalize();
        }


        // 애니메이션
        if (_animator != null)
        {
            _animator.SetFloat("fSpeed", input.magnitude);
        }


        // 이동 방향
        Vector3 moveDir = BuildMoveDirection(input);


        // 달리기
        float speed = _walkSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed *= _runMultiplier;
        }


        TickGravity();


        Vector3 velocity = moveDir * speed;
        velocity.y = _verticalVel;

        _controller.Move
        (
            velocity * Time.deltaTime
        );


        TickRotate();
    }


    private Vector3 BuildMoveDirection(Vector3 input)
    {
        if (_cameraTr == null)
        {
            return input.normalized;
        }


        Vector3 camForward = _cameraTr.forward;
        Vector3 camRight = _cameraTr.right;

        camForward.y = 0.0f;
        camRight.y = 0.0f;

        camForward.Normalize();
        camRight.Normalize();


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
            _verticalVel +=
                _gravity * Time.deltaTime;
        }
    }


    private void TickRotate()
    {
        if (_cameraTr == null)
        {
            return;
        }


        Vector3 lookDirection =
            _cameraTr.forward;

        lookDirection.y = 0.0f;


        if (lookDirection.magnitude < 0.01f)
        {
            return;
        }


        lookDirection.Normalize();


        Quaternion targetRot =
            Quaternion.LookRotation(lookDirection);


        transform.rotation = Quaternion.Slerp
        (
            transform.rotation,
            targetRot,
            _rotateSpeed * Time.deltaTime
        );
    }
}