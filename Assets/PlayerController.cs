using UnityEngine;

/// <summary>
/// 角色腳本：左右移動 + 接住掉落物後通知 GameDirector 更新分數。
/// 角色需要：Collider + Rigidbody（可勾 Is Kinematic），並設 Tag 為 "Player"。
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float moveSpeed = 8f;
    public float minX = -8f;
    public float maxX = 8f;

    void Update()
    {
        // 遊戲結束就不能動
        if (GameDirector.Instance != null && !GameDirector.Instance.IsPlaying) return;

        float h = Input.GetAxis("Horizontal"); // A/D 或 左右方向鍵
        Vector3 pos = transform.position;
        pos.x += h * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    // 掉落物的 Collider 需勾選 Is Trigger
    void OnTriggerEnter(Collider other)
    {
        FallingItem item = other.GetComponent<FallingItem>();
        if (item == null) return;

        // 通知 Director 更新分數
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.AddMoney(item.value);
        }

        Destroy(other.gameObject); // 被接住後消失
    }
}