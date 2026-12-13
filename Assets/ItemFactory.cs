using UnityEngine;

/// <summary>
/// 產生器 (Factory)：每隔一段時間隨機產生金幣 / 銀幣 / 銅幣。
/// Interval / Speed / Rate 都可以在 Inspector 調整。
/// </summary>
public class ItemFactory : MonoBehaviour
{
    [System.Serializable]
    public class ItemType
    {
        public string name;          // 方便辨識：Gold / Silver / Copper
        public GameObject prefab;    // 對應的 Prefab
        [Range(0f, 1f)]
        public float rate = 0.33f;   // 出現機率權重（不用剛好加總為 1）
    }

    [Header("掉落物種類與機率 (Rate)")]
    public ItemType[] items;

    [Header("產生間隔 (Interval)")]
    public float interval = 1f;

    [Header("掉落速度 (Speed)")]
    public float minSpeed = 3f;
    public float maxSpeed = 7f;

    [Header("產生位置（畫面左 → 右隨機）")]
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 7f;
    public float spawnZ = 0f;

    float timer;

    void Update()
    {
        if (GameDirector.Instance != null && !GameDirector.Instance.IsPlaying) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        ItemType chosen = PickByRate();
        if (chosen == null || chosen.prefab == null) return;

        Vector3 pos = new Vector3(Random.Range(minX, maxX), spawnY, spawnZ);
        GameObject obj = Instantiate(chosen.prefab, pos, Quaternion.identity);

        FallingItem fi = obj.GetComponent<FallingItem>();
        if (fi != null)
        {
            fi.fallSpeed = Random.Range(minSpeed, maxSpeed);
        }
    }

    // 依 Rate 權重抽選
    ItemType PickByRate()
    {
        float total = 0f;
        foreach (var it in items) total += it.rate;
        if (total <= 0f) return null;

        float r = Random.Range(0f, total);
        float acc = 0f;
        foreach (var it in items)
        {
            acc += it.rate;
            if (r <= acc) return it;
        }
        return items[items.Length - 1];
    }
}