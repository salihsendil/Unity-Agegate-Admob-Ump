using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AgeGatePanelController : MonoBehaviour
{
    //[Header("UI")]
    //[SerializeField] private WarningTextAnimator warningText;

    [Header("Dropdowns")]
    [SerializeField] private TMP_Dropdown monthDropdown;
    [SerializeField] private TMP_Dropdown dayDropdown;
    [SerializeField] private TMP_Dropdown yearDropdown;

    [Header("Button")]
    [SerializeField] private Button confirmButton;

    [Header("Settings")]
    [SerializeField] private int minYear;


    private readonly List<string> months = new List<string>(12)
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    private int CurrentYear => DateTime.Now.Year;


    /// <summary>
    /// Invoked when the birth date is confirmed.
    /// </summary>
    public event Action<DateTime> OnBirthDateConfirmed;


    private void Start()
    {
        FillMonthOptions();
        FillYearOptions();
        UpdateDays();

        monthDropdown.onValueChanged.AddListener(_ => UpdateDays());
        yearDropdown.onValueChanged.AddListener(_ => UpdateDays());
        confirmButton.onClick.AddListener(OnConfirmClicked);
    }

    private void FillMonthOptions()
    {
        monthDropdown.ClearOptions();
        var options = new List<string> { "Month" };
        options.AddRange(months);
        monthDropdown.AddOptions(options);
    }

    private void FillYearOptions()
    {
        yearDropdown.ClearOptions();

        List<string> years = new() { "Year" };
        for (int i = CurrentYear; i >= minYear; i--)
            years.Add(i.ToString());

        yearDropdown.AddOptions(years);
    }

    private void UpdateDays()
    {
        int selectedDayIndex = dayDropdown.value;
        int selectedYear = yearDropdown.value > 0 ? GetSelectedYear() : 2000;
        int selectedMonth = monthDropdown.value > 0 ? monthDropdown.value : 1;
        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

        dayDropdown.ClearOptions();
        var options = new List<string> { "Day" };

        for (int day = 1; day <= daysInMonth; day++)
            options.Add(day.ToString("00"));

        dayDropdown.AddOptions(options);
        dayDropdown.value = Mathf.Clamp(selectedDayIndex, 0, daysInMonth);
    }

    private int GetSelectedYear()
    {
        return CurrentYear - (yearDropdown.value - 1);
    }

    private DateTime GetSelectedBirthDate()
    {
        int year = GetSelectedYear();
        int month = monthDropdown.value;
        int day = dayDropdown.value;
        return new DateTime(year, month, day);
    }

    private void OnConfirmClicked()
    {
        bool isDateSelected = dayDropdown.value != 0 && monthDropdown.value != 0 && yearDropdown.value != 0;
        DateTime birthDate = !isDateSelected ? default : GetSelectedBirthDate();
        bool isDateValid = birthDate.Date <= DateTime.Today;

        if (!isDateSelected || !isDateValid)
        {
            //warningText.ShowWarning("Please select your age!");
            Debug.Log("geçerli bir yaþ girin!");
            return;
        }

        OnBirthDateConfirmed?.Invoke(birthDate);

        Debug.Log($"Doðum Tarihi: {birthDate:dd.MM.yyyy}");
    }
}