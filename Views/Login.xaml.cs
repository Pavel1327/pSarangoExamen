using System;
using System.Collections.Generic;

namespace pSarangoExamen.Views;

public partial class Login : ContentPage
{
    // Matriz 3x2 (USUARIO, CONTRASEÑA)
    private readonly string[,] _credMatriz = new string[3, 2]
    {
        { "estudiante2025", "moviles" },
        { "uisrael",        "2025"    },
        { "sistemas",       "2025_1"  }
    };

    private readonly Dictionary<string, string> _cred; // para validar rápido

    public Login()
    {
        InitializeComponent();

        _cred = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { _credMatriz[0,0], _credMatriz[0,1] },
            { _credMatriz[1,0], _credMatriz[1,1] },
            { _credMatriz[2,0], _credMatriz[2,1] }
        };

        // UX: Enter en usuario -> foco en contraseña; Enter en contraseña -> iniciar
        txtUsuario.Completed += (_, __) => txtPassword.Focus();
        txtPassword.Completed += (_, __) => BtnIniciar_Clicked(_, EventArgs.Empty);
    }

    private async void BtnIniciar_Clicked(object sender, EventArgs e)
    {
        var user = txtUsuario.Text?.Trim() ?? "";
        var pass = txtPassword.Text ?? "";

        if (_cred.TryGetValue(user, out var ok) && ok == pass)
        {
            // Enviar usuario a la siguiente ventana
            await Navigation.PushAsync(new Registro(user));
        }
        else
        {
            await DisplayAlert("Dato incorrecto", "Usuario/Contraseña inválidos.", "Cerrar");
        }
    }

    private async void BtnAcercaDe_Clicked(object sender, EventArgs e)
    {
        var user = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "(sin sesión)" : txtUsuario.Text.Trim();
        await DisplayAlert("Acerca de", $"Estudiante: Pavel Sarango\nUsuario conectado: {user}", "Cerrar");
    }
}
