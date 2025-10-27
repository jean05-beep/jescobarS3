using Microsoft.Maui.Controls;

namespace jescobarS3.Views
{
    public partial class Login : ContentPage
    {
        string[] usuarios = { "Carlos", "Ana", "Jose" };
        string[] contraseñas = { "carlos123", "ana123", "jose123" };

        public Login()
        {
            InitializeComponent();
        }

        private async void btnIngresar_Clicked(object sender, EventArgs e)
        {
            string user = txtUsuario.Text?.Trim();
            string pass = txtPassword.Text?.Trim();

            // Validar usuario y contraseña
            for (int i = 0; i < usuarios.Length; i++)
            {
                if (user == usuarios[i] && pass == contraseñas[i])
                {
                    await DisplayAlert("Bienvenido", $"Hola {user}, ¡bienvenido al sistema!", "OK");
                    await Navigation.PushAsync(new Estudiante(user)); // Ir a la pantalla de notas
                    return;
                }
            }

            lblMensaje.Text = "Usuario o contraseña incorrectos.";
        }
    }
}
