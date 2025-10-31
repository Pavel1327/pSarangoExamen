using System.Globalization;

namespace pSarangoExamen.Views;

public partial class Registro : ContentPage
{
    // Usuario conectado (opcional)
    private readonly string _usuario;

    // Reglas del negocio
    private const double CostoUps = 300.0;
    private const double AnticipoPct = 0.15;          // 15% al reservar
    private const double RecargoCuotaPctCosto = 0.05; // 5% del costo en cada cuota

    // Datos calculados (para pasar luego al Resumen si quieres)
    private double _montoInicial;
    private double _cuotaMensual;
    private double _pagoTotal;

    // 1) Constructor sin parámetros (por si navegas sin usuario)
    public Registro() : this("-") { }

    // 2) Constructor con usuario (llamado desde Login)
    public Registro(string usuarioConectado)
    {
        InitializeComponent();

        _usuario = string.IsNullOrWhiteSpace(usuarioConectado) ? "-" : usuarioConectado;
        lblUsuario.Text = $"Usuario conectado: {_usuario}";

        // Inicializar controles
        pkVa.ItemsSource = new[] { "500", "750", "1000" };
        pkCiudad.ItemsSource = new[] { "Quito", "Guayaquil", "Cuenca", "Ambato", "Ibarra" };
        dpFecha.Date = DateTime.Today;

        // Por defecto, sugerir anticipo 15% de 300 = 45
        txtMontoInicial.Text = (CostoUps * AnticipoPct).ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void BtnCalcular_Clicked(object sender, EventArgs e)
    {
        // Leer monto inicial o usar 15% si viene vacío/incorrecto
        if (!double.TryParse(txtMontoInicial.Text?.Replace(',', '.'),
                             NumberStyles.Float, CultureInfo.InvariantCulture, out _montoInicial))
        {
            _montoInicial = Math.Round(CostoUps * AnticipoPct, 2);
            txtMontoInicial.Text = _montoInicial.ToString("0.00", CultureInfo.InvariantCulture);
        }

        // saldo = costo - anticipo
        double saldo = CostoUps - _montoInicial;                // si inicial=45 ? saldo=255
        double recargoPorCuota = Math.Round(CostoUps * RecargoCuotaPctCosto, 2); // 15
        _cuotaMensual = Math.Round((saldo / 3.0) + recargoPorCuota, 2);          // 85 + 15 = 100
        _pagoTotal = Math.Round(_montoInicial + 3 * _cuotaMensual, 2);           // 45 + 300 = 345

        txtCuotaMensual.Text = _cuotaMensual.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async void BtnVerResumen_Clicked(object sender, EventArgs e)
    {
        // Asegurar que haya cálculo
        if (string.IsNullOrWhiteSpace(txtCuotaMensual.Text))
        {
            BtnCalcular_Clicked(sender, e);
        }

        // Si aún no tienes implementada la página Resumen puedes dejar este DisplayAlert temporal:
        await DisplayAlert("Resumen preliminar",
            $"Usuario: {_usuario}\n" +
            $"Nombre: {txtNombre.Text}\n" +
            $"Apellido: {txtApellido.Text}\n" +
            $"VA: {pkVa.SelectedItem}\n" +
            $"Fecha: {dpFecha.Date:dd/MM/yyyy}\n" +
            $"Ciudad: {pkCiudad.SelectedItem}\n\n" +
            $"Monto Inicial: {_montoInicial:0.00}\n" +
            $"Cuota mensual: {_cuotaMensual:0.00}\n" +
            $"Pago Total: {_pagoTotal:0.00}",
            "Cerrar");

        // Cuando tengas tu página Resumen, cambia por:
        // await Navigation.PushAsync(new Resumen(
        //     _usuario, txtNombre.Text, txtApellido.Text, pkVa.SelectedItem?.ToString(),
        //     dpFecha.Date, pkCiudad.SelectedItem?.ToString(),
        //     _montoInicial, _cuotaMensual, _pagoTotal));
    }
}
