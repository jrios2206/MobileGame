using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.LevelPlay;

public class AdsManagerScript : MonoBehaviour
{
    public static AdsManagerScript Instance;

    [SerializeField] private string appKey;
    [SerializeField] private string interstitialAdKey;
    [SerializeField] private int showEveryNthDeath = 2;

    private LevelPlayInterstitialAd interstitialAd;
    private int deaths;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;
        SceneManager.sceneLoaded += OnSceneLoaded;

        LevelPlay.Init(appKey);
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Game Over") return;

        deaths++;
        if (deaths % showEveryNthDeath == 0)
        {
            ShowInterstitial();
        }
    }

    private void OnInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log("LevelPlay init success");

        interstitialAd = new LevelPlayInterstitialAd(interstitialAdKey);

        interstitialAd.OnAdLoaded += (info) => Debug.Log("Interstitial Loaded");
        interstitialAd.OnAdLoadFailed += (error) => Debug.LogError($"Interstitial Load Failed: {error.ErrorMessage}");
        interstitialAd.OnAdDisplayed += (info) => Debug.Log("Interstitial Displayed");
        interstitialAd.OnAdClosed += (info) =>
        {
            Debug.Log("Interstitial Closed. Prefetching next ad...");
            LoadInterstitial();
        };

        LoadInterstitial();
    }

    public void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.LoadAd();
        }
    }

    public void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.IsAdReady())
        {
            interstitialAd.ShowAd();
        }
        else
        {
            Debug.LogWarning("Interstitial ad is not ready yet.");
        }
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogWarning($"LevelPlay init error: {error.ErrorMessage}");
    }
}
