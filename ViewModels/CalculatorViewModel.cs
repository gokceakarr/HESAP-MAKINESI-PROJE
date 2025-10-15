// Gerekli kütüphanelerin referansları
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

// PROJE ADINIZA GÖRE DÜZELTİLDİ:
// Bu satır, ViewModel'in CalculatorService sınıfını bulabilmesini sağlar.
using MauiHesapMakinesi.Services;

// PROJE ADINIZA GÖRE DÜZELTİLDİ:
// Bu, bu dosyanın projenizdeki doğru "adresini" belirtir.
namespace MauiHesapMakinesi.ViewModels
{
    public partial class CalculatorViewModel : ObservableObject
    {
        private readonly CalculatorService _calculatorService;

        [ObservableProperty]
        private string displayText;

        public CalculatorViewModel(CalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
            displayText = _calculatorService.DisplayValue;
        }

        private void UpdateDisplay() => DisplayText = _calculatorService.DisplayValue;

        [RelayCommand] private void InputDigit(string digit) { _calculatorService.InputDigit(digit); UpdateDisplay(); }
        
        [RelayCommand] private void InputOperator(string op) { _calculatorService.InputOperator(op); UpdateDisplay(); }
        
        [RelayCommand] private void InputFunction(string func) { _calculatorService.InputFunction(func); UpdateDisplay(); }
        
        [RelayCommand] private void Calculate() { _calculatorService.Calculate(); UpdateDisplay(); }
        
        [RelayCommand] private void ClearAll() { _calculatorService.ClearAll(); UpdateDisplay(); }
        
        [RelayCommand] private void Backspace() { _calculatorService.Backspace(); UpdateDisplay(); }
    }
}