using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public Camera fpsCam;
    public float range = 100f;

    void Update()
    {
        // Pastikan game lagi jalan dan gak ngeklik pas di menu
        if (Time.timeScale > 0f && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Mengambil titik tengah layar (0.5, 0.5) sebagai asal mula peluru/raycast
        Vector3 rayOrigin = fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        // Tembakkan Raycast mulai dari titik tengah layar lurus ke depan kamera
        if (Physics.Raycast(rayOrigin, fpsCam.transform.forward, out hit, range))
        {
            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.Hit();
                // Lapor ke GameManager kalau TEMBAKAN KENA (Hit)
                GameManager.Instance.RegisterShot(true);
            }
            else
            {
                // Kalau kena dinding atau objek lain, dihitung MISS
                GameManager.Instance.RegisterShot(false);
            }
        }
        else
        {
            // Kalau nembak ke langit kosong/luar arena, dihitung MISS
            GameManager.Instance.RegisterShot(false);
        }
    }
}