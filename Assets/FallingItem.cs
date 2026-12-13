using UnityEngine;

/// <summary>
/// 掉落物腳本：金幣 / 銀幣 / 銅幣共用，掛在各自的 Prefab 上。
/// - 由上往下掉落
/// - 掉出畫面下方自動 Destroy
/// - 被角色接住時由 PlayerController 觸發（見 PlayerController.OnTriggerEnter）
/// </summary>
public class FallingItem : MonoBehaviour
{
    [Header("物品設定")]
    public int value = 10;          // 金幣 1000 / 銀幣 100 / 銅幣 10
    public float fallSpeed = 5f;    // 由 Factory 生成時會覆寫

    [Header("掉出畫面")]
    public float destroyY = -6f;    // 低於這個高度就自動刪除

    void Update()
    {
        // 往下掉落
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        // 掉出畫面自動 Destroy
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}