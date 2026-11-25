using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverBasit : MonoBehaviour
{
    [Header("Ayarlar")]
    public CanvasGroup siyahPerde; 
    public float beklemeSuresi = 5f; 
    public float kararmaHizi = 1.2f; 

    void Start()
    {
        StartCoroutine(KapanisSekansi());
    }

    IEnumerator KapanisSekansi()
    {
        // 1. ADIM: Görseli izleme süresi
        yield return new WaitForSeconds(beklemeSuresi);

        // 2. ADIM: Siyah perdenin yavaşça kararması
        float alpha = 0;
        while (alpha < 1)
        {
            alpha += Time.deltaTime * kararmaHizi;
            siyahPerde.alpha = alpha; 
            yield return null; 
        }

        // 3. ADIM: Ana Menüye geçiş
        SceneManager.LoadScene("Main_Menu");
    }
}