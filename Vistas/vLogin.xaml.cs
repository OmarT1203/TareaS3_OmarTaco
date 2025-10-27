using System;
using System.Collections.Generic;

namespace OtacoT2.Vistas
{
    public partial class vLogin : ContentPage
    {
        
        private readonly Dictionary<string, string> credenciales = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Carlos", "carlos123" },
            { "Ana", "ana123" },
            { "Jose", "jose123" }
        };

        public vLogin()
        {
            InitializeComponent();
        }

        private async void btnIngresar_Clicked(object sender, EventArgs e)
        {
            
            string usuario = txtUsuario?.Text?.Trim() ?? string.Empty;
            string clave = txtPassword?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                await DisplayAlert("Error", "Ingrese usuario y contraseña", "OK");
                return;
            }

            
            if (credenciales.TryGetValue(usuario, out string passwordEsperada))
            {
                if (passwordEsperada == clave)
                {
                    
                    await DisplayAlert("Bienvenido", $"Hola {usuario}, bienvenido al sistema.", "OK");
                    await Navigation.PushAsync(new vInicio(usuario));
                }
                else
                {
                    await DisplayAlert("Acceso denegado", "Contraseña incorrecta", "Intentar nuevamente");
                }
            }
            else
            {
                await DisplayAlert("Acceso denegado", "Usuario no encontrado", "Intentar nuevamente");
            }
        }
    }
}
