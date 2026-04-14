namespace VehiculoMAUI.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage() => InitializeComponent();

    async void OnVehiculosClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("ListaVehiculosPage");

    async void OnMantenimientosClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("RegistrarMantenimientoPage");

    async void OnReportesFallasClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("ReporteFallaPage");

    async void OnCatalogosClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("CatalogosPage");
}