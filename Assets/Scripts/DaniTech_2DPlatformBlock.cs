using UnityEngine;

public class DaniTech_2DPlatformBlock : DaniTech_2DFieldObject
{
    private int _platformInstanceId;
    private string _fieldObjectDataId;

    [SerializeField] private Rigidbody2D Rigidbody2D_Platform;
    [SerializeField] private BoxCollider2D BoxCollider2D_Platform;

    // 부모의 함수를 재정의하여 발판만의 초기화 로직을 수행합니다.
    public override void InitFieldObjectInfoOnCreated(int instanceId, string dataId)
    {
        _platformInstanceId = instanceId;
        _fieldObjectDataId = dataId;

        var specData = DaniTechGameDataManager.Instance.GetDNFieldObjectData(_fieldObjectDataId);
        if (specData != null)
        {
            InitializePlatformSpec(specData);
        }
    }

    private void InitializePlatformSpec(DNFieldObjectData specData)
    {
        this.gameObject.name = $"Platform_{specData.Name}_{_platformInstanceId}";
    }
}