namespace VehiculoMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("ListaVehiculosPage", typeof(Views.ListaVehiculosPage));
        Routing.RegisterRoute("RegistrarVehiculoPage", typeof(Views.RegistrarVehiculoPage));
        Routing.RegisterRoute("DetalleVehiculoPage", typeof(Views.DetalleVehiculoPage));
        Routing.RegisterRoute("RegistrarMantenimientoPage", typeof(Views.RegistrarMantenimientoPage));
        Routing.RegisterRoute("HistorialMantenimientosPage", typeof(Views.HistorialMantenimientosPage));
        Routing.RegisterRoute("ReporteFallaPage", typeof(Views.ReporteFallaPage));
        Routing.RegisterRoute("ReporteServiciosVehiculoPage", typeof(Views.ReporteServiciosVehiculoPage));
        Routing.RegisterRoute("VehiculosMasIncidenciasPage", typeof(Views.VehiculosMasIncidenciasPage));
        Routing.RegisterRoute("CatalogosPage", typeof(Views.CatalogosPage));
    }
}