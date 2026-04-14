namespace VehiculoMAUI.Views;

public partial class ListaVehiculosPage : ContentPage
{
    public ListaVehiculosPage() => InitializeComponent();

    async void OnVerDetalleClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("DetalleVehiculoPage");

    async void OnRegistrarClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("RegistrarVehiculoPage");
}