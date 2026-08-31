using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraMovement : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private Transform _target;

    [Header("카메라")]
    [SerializeField] private float _distance = 4.0f;
    [SerializeField] private float _targetHeight = 0.5f;

    [Header("회전")]
    [SerializeField] private float _mouseSpeed = 3.0f;
    [SerializeField] private float _minRotationX = -20.0f;
    [SerializeField] private float _maxRotationX = 60.0f;
    #endregion


    #region 내부 변수
    private float _rotationX = 15.0f;
    private float _rotationY = 0.0f;
    #endregion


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
            return;
        }

        // 카메라가 바라볼 위치
        Vector3 targetPosition = _target.position;
        targetPosition.y += _targetHeight;

        // 마우스 입력으로 카메라 회전값 생성
        Quaternion rotation = Quaternion.Euler
        (
            _rotationX,
            _rotationY,
            0.0f
        );

        // 타겟으로부터 카메라가 떨어질 위치 계산
        Vector3 offset = rotation * new Vector3
        (
            0.0f,
            0.0f,
            -_distance
        );

        // 실제 카메라 위치
        transform.position = targetPosition + offset;

        // 플레이어 방향 바라보기
        transform.LookAt(targetPosition);
    }
}
