// Dosyanın tüm içeriğini bununla değiştirin
using MauiHesapMakinesi.ViewModels;

namespace MauiHesapMakinesi.Views;

public partial class ScientificCalculatorPage : ContentPage
{
    public ScientificCalculatorPage(CalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}