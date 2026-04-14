namespace VehiculoMAUI.Views;

public partial class DetalleVehiculoPage : ContentPage
{
    public DetalleVehiculoPage() => InitializeComponent();

    async void OnHistorialClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("HistorialMantenimientosPage");

    async void OnAgregarManttoClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("RegistrarMantenimientoPage");
}