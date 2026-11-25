using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Ana menü ve ayarlar ekranını yönetir.
/// Butonların OnClick ve Toggle'ların dinleyicileri bu scriptteki public metotlara / olaylara bağlanır.
/// </summary>
public class MenuManager : MonoBehaviour
{
    // --- PlayerPrefs anahtarları ---
    private const string MusicPrefKey = "MusicEnabled";
    private const string SfxPrefKey = "SfxEnabled";

    [Header("Paneller — Inspector'dan sürükleyip bırakın")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("Geçiş Efekti (Image) Ayarları")]
    [Tooltip("Geçiş yaparken yavaşça belirecek olan tam ekran Image nesnesi.")]
    public Image fadeImage; 
    
    [Tooltip("Geçişin saniye cinsinden süresi.")]
    public float fadeDuration = 2f; 

    [Header("Ses — Toggle'lar")]
    public Toggle musicToggle;
    public Toggle sfxToggle;

    [Header("Ses — İsteğe bağlı AudioSource listeleri")]
    public AudioSource[] musicSources;
    public AudioSource[] sfxSources;

    [Header("Oyun sahnesi")]
    [SerializeField]
    private string gameSceneName = "GameScene";

    [SerializeField]
    private bool useBuildIndexInstead;

    [SerializeField]
    private int gameSceneBuildIndex = 1;

    private void Start()
    {
        bool musicOn = PlayerPrefs.GetInt(MusicPrefKey, 1) == 1;
        bool sfxOn = PlayerPrefs.GetInt(SfxPrefKey, 1) == 1;

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(musicOn);
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        }

        if (sfxToggle != null)
        {
            sfxToggle.SetIsOnWithoutNotify(sfxOn);
            sfxToggle.onValueChanged.AddListener(OnSfxToggleChanged);
        }

        ApplyMusicState(musicOn);
        ApplySfxState(sfxOn);

        // Başlangıçta fade nesnesini gizle ve saydam yap
        if (fadeImage != null)
        {
            Color startColor = fadeImage.color;
            startColor.a = 0f;
            fadeImage.color = startColor;
            
            fadeImage.gameObject.SetActive(false);
        }

        ShowMainMenu();
    }

    private void OnDestroy()
    {
        if (musicToggle != null)
            musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);

        if (sfxToggle != null)
            sfxToggle.onValueChanged.RemoveListener(OnSfxToggleChanged);
    }

    // ========== Ana menü / Ayarlar panel geçişi ==========

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings() { ShowMainMenu(); }
    public void AyarlariAc() { OpenSettings(); }
    public void GeriDon() { CloseSettings(); }
    public void AnaMenuyeDon() { ShowMainMenu(); }

    // ========== Oyun başlat / Çıkış ==========

    public void PlayGame()
    {
        // Butona tıkladığımızda etkileşimleri kapatmak iyi bir fikirdir (art arda tıklamayı önler)
        if (fadeImage != null)
        {
            fadeImage.raycastTarget = true; // Geçiş sırasında arkaya tıklanmasını engeller
        }
        
        // Coroutine başlatılıyor
        StartCoroutine(FadeAndLoadScene());
    }

    public void StartGame() { PlayGame(); }
    public void Baslat() { PlayGame(); }

    /// <summary>Image'ın Alpha değerini 0'dan 1'e çıkarır ve ardından sahneyi yükler.</summary>
    private IEnumerator FadeAndLoadScene()
    {
        if (fadeImage != null)
        {
            // Image nesnesini aktif et
            fadeImage.gameObject.SetActive(true);
            
            float elapsedTime = 0f;
            Color imgColor = fadeImage.color;

            // fadeDuration boyunca alpha değerini 0'dan 1'e yavaşça artır
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                imgColor.a = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
                fadeImage.color = imgColor;
                yield return null; 
            }

            // Döngü bittiğinde tam görünür olduğundan emin ol
            imgColor.a = 1f;
            fadeImage.color = imgColor;
        }
        else
        {
            Debug.LogWarning("Fade Image atanmadı! Sahne doğrudan yükleniyor.");
        }

        // Sahneyi yükle
        if (useBuildIndexInstead)
        {
            SceneManager.LoadScene(gameSceneBuildIndex);
        }
        else if (!string.IsNullOrEmpty(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogWarning("MenuManager: Oyun sahnesi atanmadı.");
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Cikis() { QuitGame(); }

    // ========== Toggle olayları ==========

    public void OnMusicToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(MusicPrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusicState(isOn);
    }

    public void OnSfxToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(SfxPrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplySfxState(isOn);
    }

    // ========== Yardımcı metotlar ==========

    private void ApplyMusicState(bool enabled)
    {
        if (musicSources == null) return;
        for (int i = 0; i < musicSources.Length; i++)
        {
            if (musicSources[i] != null) musicSources[i].mute = !enabled;
        }
    }

    private void ApplySfxState(bool enabled)
    {
        if (sfxSources == null) return;
        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (sfxSources[i] != null) sfxSources[i].mute = !enabled;
        }
    }
}