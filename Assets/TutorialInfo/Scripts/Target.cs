using UnityEngine;

public class Target : MonoBehaviour
{
    private TargetSpawner spawner;

    public void Setup(TargetSpawner spawnerInstance)
    {
        spawner = spawnerInstance;
    }

    public void Hit()
    {
        if (spawner != null)
        {
            spawner.TargetDestroyed();
        }
        Destroy(gameObject);
    }
}