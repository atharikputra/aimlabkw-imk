using UnityEngine;

public class FPSManager : MonoBehaviour
{
    [Header("FPS Settings")]
    // Set angka ini sesuai dengan refresh rate monitor lu (misal: 60, 144, 240, 360)
    public int targetFrameRate = 144; 
    public bool useVSync = false;

    void Awake()
    {
        // Jalankan pembatasan FPS dari awal game sebelum scene render penuh
        ApplyFPSLimit();
    }

    public void ApplyFPSLimit()
    {
        if (useVSync)
        {
            // Jika VSync aktif, FPS otomatis ngunci ngikutin refresh rate monitor OS
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            // Matikan VSync dan kunci FPS ke angka target biar stabil gak lompat-lompat
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
        }
    }

    // Fungsi ini bisa dipanggil nanti kalau lu mau buat settingan FPS dinamis di menu options
    public void ChangeTargetFPS(int newFPS)
    {
        targetFrameRate = newFPS;
        ApplyFPSLimit();
    }
}