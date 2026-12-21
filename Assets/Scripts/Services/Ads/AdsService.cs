using GoogleMobileAds.Api;
using System;
using UnityEngine;

public class AdsService
{
    #region Var_Banner_Ads

    //Banner
#if UNITY_ANDROID
    private const string bannerAdUnitId = "ca-app-pub-3940256099942544/9214589741";
#elif UNITY_IPHONE
        private const string bannerAdUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
    private const string bannerAdUnitId = "unused";
#endif

    private BannerView bannerView;

    #endregion

    #region Var_Interstitial_Ads

    //Interstitial
#if UNITY_ANDROID
    private const string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IPHONE
        private const string interstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
    private const string interstitialAdUnitId = "unused";
#endif

    private InterstitialAd interstitialAd;
    private bool isInterstitialLoaded;
    public bool IsInterstitialAdReady => interstitialAd != null && interstitialAd.CanShowAd();

    #endregion

    #region Var_Rewarded_Ads

    //Rewarded
#if UNITY_ANDROID
    private const string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IPHONE
        private const string rewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string rewardedAdUnitId = "unused";
#endif

    private RewardedAd rewardedAd;
    public bool IsRewardedAdReady => rewardedAd != null && rewardedAd.CanShowAd();
    public event Action<bool> OnRewardedAdReady;

    #endregion


    public void InitializeAds(int age)
    {
        Debug.Log("ads baþlýyor");

        RequestConfiguration requestConfiguration = new RequestConfiguration
        {
            AgeRestrictedTreatment = age switch
            {
                < 13 => AgeRestrictedTreatment.Child,
                < 18 => AgeRestrictedTreatment.Teen,
                _ => AgeRestrictedTreatment.Unspecified
            }
        };

        MobileAds.SetRequestConfiguration(requestConfiguration);

        MobileAds.Initialize(initStatus =>
        {
            LoadBannerAd();
            LoadInterstitialAd();
            LoadRewardedAd();

        });
    }

    #region Banner_Ads

    public void CreateBannerView()
    {
        if (bannerView != null)
            DestroyBannerAd();

        //AdSize adaptiveSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
        //AdSize adSize = AdSize.Banner;

        int deviceWidth = MobileAds.Utils.GetDeviceSafeWidth();
        AdSize adaptiveSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(deviceWidth);
        bannerView = new BannerView(bannerAdUnitId, adaptiveSize, AdPosition.Bottom);
    }

    public void LoadBannerAd()
    {
        if (bannerView == null)
            CreateBannerView();

        var adRequest = new AdRequest();
        bannerView.LoadAd(adRequest);
    }

    public void ShowBannerAd()
    {
        if (bannerView != null)
            bannerView.Show();
    }

    public void HideBannerAd()
    {
        if (bannerView != null)
            bannerView.Hide();
    }

    public void DestroyBannerAd()
    {
        Debug.Log("desty");
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    #endregion


    #region IntersitialAds

    public void LoadInterstitialAd()
    {
        if (interstitialAd != null || isInterstitialLoaded)
            return;

        isInterstitialLoaded = true;

        var adRequest = new AdRequest();

        InterstitialAd.Load(interstitialAdUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            isInterstitialLoaded = false;

            if (error != null)
                return;

            if (ad == null)
                return;

            interstitialAd = ad;

            interstitialAd.OnAdFullScreenContentClosed += HandleInterstitialAdClosed;
            interstitialAd.OnAdFullScreenContentFailed += HandleInterstitialAdFailed;
        });
    }

    public void ShowInterstitialAd()
    {
        if (!IsInterstitialAdReady)
            return;

        interstitialAd.Show();
    }

    private void HandleInterstitialAdClosed() => DestroyInterstitialAd();

    private void HandleInterstitialAdFailed(AdError error) => DestroyInterstitialAd();

    public void DestroyInterstitialAd()
    {
        if (interstitialAd == null)
            return;

        interstitialAd.OnAdFullScreenContentClosed -= HandleInterstitialAdClosed;
        interstitialAd.OnAdFullScreenContentFailed -= HandleInterstitialAdFailed;

        interstitialAd.Destroy();
        interstitialAd = null;

        LoadInterstitialAd();
    }

    #endregion


    #region RewardedAds

    public void LoadRewardedAd()
    {
        if (rewardedAd != null)
            return;

        var adRequest = new AdRequest();

        RewardedAd.Load(rewardedAdUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                OnRewardedAdReady?.Invoke(false);
                return;
            }

            rewardedAd = ad;

            rewardedAd.OnAdFullScreenContentClosed += HandleRewardedAdClosed;
            rewardedAd.OnAdFullScreenContentFailed += HandleRewardedAdFailed;

            OnRewardedAdReady?.Invoke(true);
        });
    }

    private void HandleRewardedAdClosed() => DestroyRewardedAd();

    private void HandleRewardedAdFailed(AdError error) => DestroyRewardedAd();

    public bool ShowRewardedAd(int rewardAmount)
    {
        if (!IsRewardedAdReady)
            return false;

        rewardedAd.Show((Reward reward) =>
        {
            Debug.Log("altýn verildi: " + rewardAmount);
            //currencyManager.Add(rewardAmount);
        });

        return true;
    }

    public void DestroyRewardedAd()
    {
        if (rewardedAd == null)
            return;

        rewardedAd.OnAdFullScreenContentClosed -= HandleRewardedAdClosed;
        rewardedAd.OnAdFullScreenContentFailed -= HandleRewardedAdFailed;

        rewardedAd.Destroy();
        rewardedAd = null;

        OnRewardedAdReady?.Invoke(false);

        LoadRewardedAd();
    }


    #endregion
}
