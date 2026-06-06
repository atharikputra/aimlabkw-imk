using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public Vector3 spawnAreaCenter;
    public Vector3 spawnAreaSize;
    public int maxTargetsOnScreen = 3;

    // Diganti dari Start() menjadi fungsi publik yang dipanggil GameManager setelah countdown selesai
    public void StartSpawning()
    {
        // Hancurkan sisa target lama (jika ada dari sisa restart)
        Target[] activeTargets = FindObjectsByType<Target>(FindObjectsSortMode.None);
        foreach (Target t in activeTargets) Destroy(t.gameObject);

        // Spawn target baru sesuai jumlah maksimal
        for (int i = 0; i < maxTargetsOnScreen; i++)
        {
            SpawnNewTarget();
        }
    }

    public void SpawnNewTarget()
    {
        float randomX = spawnAreaCenter.x + Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2);
        float randomY = spawnAreaCenter.y + Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2);
        float lockedZ = spawnAreaCenter.z;

        Vector3 randomPos = new Vector3(randomX, randomY, lockedZ);

        GameObject newTarget = Instantiate(targetPrefab, randomPos, Quaternion.identity);
        newTarget.GetComponent<Target>().Setup(this);
    }

    public void TargetDestroyed()
    {
        // Cegah spawn baru jika komponen spawner sedang dimatikan (saat game over/menu)
        if (!enabled) return; 
        SpawnNewTarget();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(spawnAreaCenter, spawnAreaSize);
    }
}