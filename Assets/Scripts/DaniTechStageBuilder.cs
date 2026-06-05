using UnityEngine;
using Cysharp.Threading.Tasks;

public class DaniTechStageBuilder : MonoBehaviour
{
    [SerializeField] private Transform Transform_SpawnSpot;

    // 1. 유니티가 정상적으로 인식할 수 있도록 일반 void로 되돌립니다. (경고 해결!)
    private void Start()
    {
        // 2. 대신 내부에서 비동기 전용 대기 함수를 호출하고 뒤에 Forget()을 붙여줍니다.
        StartAsync().Forget();
    }

    // 3. 실제 0.5초 대기하고 발판을 스폰하는 로직은 이 비동기 함수가 처리합니다.
    private async UniTaskVoid StartAsync()
    {
        // 다른 데이터/오브젝트 매니저들이 완전히 깨어날 때까지 0.5초 대기
        await UniTask.Delay(500);

        // 안전하게 발판 소환 실행
        BuildPlatform();
    }

    private void BuildPlatform()
    {
        string platformDataId = "PLATFORM_STONE_01";
        Transform spawnTarget = Transform_SpawnSpot != null ? Transform_SpawnSpot : this.transform;

        // 매니저를 통해 비동기로 발판 소환
        DaniTechGameObjectManager.Inst.CreateFieldObject(platformDataId, spawnTarget).Forget();
    }
}
