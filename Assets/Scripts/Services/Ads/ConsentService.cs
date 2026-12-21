using System;
using System.Globalization;
using GoogleMobileAds.Ump.Api;

public class ConsentService
{
    public event Action OnConsentFlowCompleted;

    private int GetConsentAgeByCountryCode()
    {
        string countryCode = RegionInfo.CurrentRegion.TwoLetterISORegionName;

        return countryCode switch
        {
            "DE" or "NL" or "PL" or "IE" => 16,
            "FR" => 15,
            "IT" or "ES" or "AT" => 14,
            "SE" or "BE" or "DK" or "FI" or "GB" => 13,
            _ => 18
        };
    }

    public void RequestConsent(int age)
    {
        bool isUnderAgeOfConsent = age < GetConsentAgeByCountryCode();
        UnityEngine.Debug.Log("baþladým");

        ConsentRequestParameters requestParameters =
            new ConsentRequestParameters
            {
                TagForUnderAgeOfConsent = isUnderAgeOfConsent
            };

        ConsentInformation.Update(
            requestParameters,
            OnConsentInfoUpdated
        );
    }

    private void OnConsentInfoUpdated(FormError error)
    {
        if (error != null)
        {
            UnityEngine.Debug.LogError(error.Message);
            OnConsentFlowCompleted?.Invoke();
            return;
        }

        ConsentForm.LoadAndShowConsentFormIfRequired(
            OnConsentFormCompleted
        );
    }

    private void OnConsentFormCompleted(FormError error)
    {
        if (error != null)
            UnityEngine.Debug.LogError(error.Message);

        OnConsentFlowCompleted?.Invoke();
    }

    public bool CanRequestAds()
    {
        return ConsentInformation.CanRequestAds();
    }

    public void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            if (error != null)
                UnityEngine.Debug.LogError(error.Message);
        });
    }
}