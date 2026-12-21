using System;
using UnityEngine;
using Zenject;

public class AgeGateService : IInitializable, IDisposable,ISaveable
{
    [Inject] private SaveService saveService;
    [Inject] private AdsService adsService;
    [Inject] private ConsentService consentService;

    private readonly AgeGatePanelController panelPrefab;
    private AgeGatePanelController ageGatePanel;

    private UserData userData;

    public SaveType GetSaveType => SaveType.UserData;


    public AgeGateService(AgeGatePanelController ageGatePrefab)
    {
        panelPrefab = ageGatePrefab;
    }

    public void Initialize()
    {
        consentService.OnConsentFlowCompleted += InitializeAds;

        LoadData();
    }

    public void Dispose()
    {
        consentService.OnConsentFlowCompleted -= InitializeAds;
    }

    public void LoadData()
    {
        userData = saveService.TryGetData<UserData>(GetSaveType);

        if (userData == null || !userData.HasAgeGateCompleted)
        {
            ShowAgeGatePanel();
            return;
        }

        DateTime birthDate = new(userData.BirthYear, userData.BirthMonth, userData.BirthDay);

        int age = CalculateAge(birthDate);
        userData.Age = age;

        SaveData();
        consentService.RequestConsent(age);
    }

    public void SaveData()
    {
        saveService.UpdateData(GetSaveType, userData);
        saveService.Save(GetSaveType);
    }

    private void ShowAgeGatePanel()
    {
        GameObject instance = UnityEngine.Object.Instantiate(panelPrefab.gameObject);
        ageGatePanel = instance.GetComponent<AgeGatePanelController>();
        ageGatePanel.OnBirthDateConfirmed += BirthDateConfirmed;
    }

    private int CalculateAge(DateTime birthDate)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }

    private void BirthDateConfirmed(DateTime birthDate)
    {
        ageGatePanel.OnBirthDateConfirmed -= BirthDateConfirmed;

        userData.HasAgeGateCompleted = true;
        userData.BirthMonth = birthDate.Month;
        userData.BirthDay = birthDate.Day;
        userData.BirthYear = birthDate.Year;

        int age = CalculateAge(birthDate);
        userData.Age = age;

        SaveData();

        UnityEngine.Object.Destroy(ageGatePanel.gameObject);

        consentService.RequestConsent(age);
    }

    private void InitializeAds()
    {
        if (!consentService.CanRequestAds())
            return;

        adsService.InitializeAds(userData.Age);
    }
}