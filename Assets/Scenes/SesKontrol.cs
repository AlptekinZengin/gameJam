using UnityEngine;

public class SesKontrol : MonoBehaviour
{
    private const string SoundPrefKey = "SoundEnabled"; 
    private bool isSoundOn; 

    [Header("Görseller")]
    [Tooltip("Sahnede sağ alttaki SES AÇIK objesi")]
    public GameObject sesAcikGorseli; 

    [Tooltip("Sahnede sağ alttaki SES KAPALI objesi")]
    public GameObject sesKapaliGorseli;

    [Header("Ses Kaynakları")]
    public AudioSource[] tumSesler; 

    private void Start()
    {
        // Oyun açıldığında önceki ayarı hatırla (Yoksa 1, yani açık kabul et)
        isSoundOn = PlayerPrefs.GetInt(SoundPrefKey, 1) == 1;
        
        // Sistemi başlat
        SistemiGuncelle();
    }

    // Butonlara basıldığında bu çalışacak
    public void SesButonunaBasildi()
    {
        isSoundOn = !isSoundOn; // Durumu tersine çevir (Açıksa kapat, kapalıysa aç)

        // Yeni durumu kaydet
        PlayerPrefs.SetInt(SoundPrefKey, isSoundOn ? 1 : 0);
        PlayerPrefs.Save();

        // Görselleri ve sesi güncelle
        SistemiGuncelle();
    }

    private void SistemiGuncelle()
    {
        // 1. Görselleri Aç/Kapat (İşte tam istediğin yer)
        if (sesAcikGorseli != null) 
            sesAcikGorseli.SetActive(isSoundOn); // Ses açıksa bu objeyi göster (true), kapalıysa gizle (false)
            
        if (sesKapaliGorseli != null) 
            sesKapaliGorseli.SetActive(!isSoundOn); // Ses açıksa bu objeyi gizle (false), kapalıysa göster (true)

        // 2. Sesleri Sustur/Aç
        if (tumSesler == null) return;
        foreach (AudioSource ses in tumSesler)
        {
            if (ses != null) 
                ses.mute = !isSoundOn; // Ses kapalıysa mute (sessiz) yap
        }
    }
}