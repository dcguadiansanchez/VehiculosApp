namespace VehiculoMAUI.Views;

public partial class CatalogosPage : ContentPage
{
    public CatalogosPage() => InitializeComponent();

    async void OnReporteServiciosClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("ReporteServiciosVehiculoPage");

    async void OnVehiculosIncidenciasClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("VehiculosMasIncidenciasPage");
}