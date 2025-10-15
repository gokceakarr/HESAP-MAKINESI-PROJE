// Dosyanın tüm içeriğini bununla değiştirin
using MauiHesapMakinesi.ViewModels;

namespace MauiHesapMakinesi.Views;

public partial class StandardCalculatorPage : ContentPage
{
    public StandardCalculatorPage(CalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}