using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraMovement : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private Transform _target;
    [SerializeField] private Camera _camera;

    [Header("기본 카메라")]
    [SerializeField] private float _distance = 4.0f;
    [SerializeField] private float _targetHeight = 0.5f;
    [SerializeField] private float _shoulderOffset = 0.7f;

    [Header("조준 카메라")]
    [SerializeField] private float _aimDistance = 2.5f;
    [SerializeField] private float _aimShoulderOffset = 0.9f;
    [SerializeField] private float _normalFov = 60.0f;
    [SerializeField] private float _aimFov = 45.0f;
    [SerializeField] private float _aimSpeed = 8.0f;

    [Header("카메라 각도 보정")]
    [SerializeField] private float _cameraAngleOffset = -30.0f;

    [Header("회전")]
    [SerializeField] private float _mouseSpeed = 3.0f;
    [SerializeField] private float _minRotationX = -60.0f;
    [SerializeField] private float _maxRotationX = 60.0f;
    #endregion


    #region 내부 변수
    private float _rotationX = 15.0f;
    private float _rotationY = 0.0f;

    private float _currentDistance;
    private float _currentShoulderOffset;
    #endregion


    private void Awake()
    {
        if (_camera == null)
        {
            _camera = GetComponent<Camera>();
        }

        CPrint.CheckNull(_target, "Camera Target 참조 누락");
        CPrint.CheckNull(_camera, "Camera 컴포넌트 참조 누락");
    }


    private void Start()
    {
        _currentDistance = _distance;
        _currentShoulderOffset = _shoulderOffset;

        if (_camera != null)
        {
            _camera.fieldOfView = _normalFov;
        }
    }


    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        _rotationY += mouseX * _mouseSpeed;
        _rotationX -= mouseY * _mouseSpeed;

        _rotationX = Mathf.Clamp
        (
            _rotationX,
            _minRotationX,
            _maxRotationX
        );
    }


    private void LateUpdate()
    {
        if (_target == null)
        {
            CPrint.Once
            (
                "CameraTargetNull",
                "CameraMovement Target을 확인하세요."
            );

            return;
        }


        bool isAim = Input.GetMouseButton(1);

        float targetDistance = _distance;
        float targetShoulderOffset = _shoulderOffset;
        float targetFov = _normalFov;


        if (isAim)
        {
            targetDistance = _aimDistance;
            targetShoulderOffset = _aimShoulderOffset;
            targetFov = _aimFov;
        }


        _currentDistance = Mathf.Lerp
        (
            _currentDistance,
            targetDistance,
            _aimSpeed * Time.deltaTime
        );

        _currentShoulderOffset = Mathf.Lerp
        (
            _currentShoulderOffset,
            targetShoulderOffset,
            _aimSpeed * Time.deltaTime
        );


        if (_camera != null)
        {
            _camera.fieldOfView = Mathf.Lerp
            (
                _camera.fieldOfView,
                targetFov,
                _aimSpeed * Time.deltaTime
            );
        }


        Vector3 targetPosition = _target.position;

        targetPosition.y += _targetHeight;


        Quaternion rotation = Quaternion.Euler
        (
            _rotationX,
            _rotationY + _cameraAngleOffset,
            0.0f
        );


        Vector3 offset = rotation * new Vector3
(
    _currentShoulderOffset,
    0.0f,
    -_currentDistance
);

        transform.position = targetPosition + offset;

        transform.rotation = rotation;
    }
}