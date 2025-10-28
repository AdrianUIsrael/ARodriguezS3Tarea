namespace ARodriguezS3Tarea.Views;

public partial class VLogin : ContentPage
{
	// Vectores con usuarios y contraseñas
    string[] users = { "Carlos", "Ana", "Jose" };
    string[] passwords = { "carlos123", "ana123", "jose123" };

    public VLogin()
	{
		InitializeComponent();
	}

    private async void btnLogin_Clicked(object sender, EventArgs e)
    {
        string usuario = entryUser.Text?.Trim();
        string clave = entryPass.Text?.Trim();

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
        {
            await DisplayAlert("Advertencia", "Debe ingresar usuario y contraseña.", "Aceptar");
            return;
        }

        // Validar credenciales
        for (int i = 0; i < users.Length; i++)
        {
            if (usuario == users[i] && clave == passwords[i])
            {
                await DisplayAlert("Bienvenido", $"Hola {usuario}, acceso correcto.", "Continuar");

                // Ir a la ventana principal pasando el nombre del usuario
                await Navigation.PushAsync(new VHome(usuario));
                return;
            }
        }

        await DisplayAlert("Error", "Usuario o contraseña incorrectos.", "Aceptar");
    }
}