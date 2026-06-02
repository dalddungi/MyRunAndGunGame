using UnityEngine;

public class LobbyObjectAnimation : MonoBehaviour
{
    [Header("위아래 부유 효과 설정")]
    [SerializeField] private bool useFloating = true;
    [SerializeField] private float floatSpeed = 2f;   // 움직이는 속도
    [SerializeField] private float floatAmplitude = 0.2f; // 움직이는 범위(높이)

    [Header("회전 효과 설정")]
    [SerializeField] private bool useRotation = false;
    [SerializeField] private float rotateSpeed = 50f;  // 초당 회전 각도

    private Vector3 startPosition;

    void Start()
    {
        // 시작할 때의 초기 위치를 저장합니다.
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. 위아래로 둥둥 떠 있는 효과
        if (useFloating)
        {
            // Mathf.Sin을 이용해 -1과 1 사이를 부드럽게 반복 운동하게 합니다.
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        // 2. 제자리 회전 효과 (2D 게임의 경우 Z축 회전)
        if (useRotation)
        {
            transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
        }
    }
}
