namespace ARodriguezS3Tarea.Views;

public partial class VHome : ContentPage
{
    string usuarioConectado;
    public VHome(string usuario)
	{
		InitializeComponent();

        usuarioConectado = usuario;

        // Mensaje de bienvenida
        DisplayAlert("Bienvenido", $"Sesión iniciada como: {usuarioConectado}", "OK");
    }

    private async void entrySeguimiento1_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;

        if (string.IsNullOrWhiteSpace(entry.Text))
            return;

        if (!double.TryParse(entry.Text, out double valor))
        {
            await DisplayAlert("Error", "Solo se permiten números.", "Aceptar");
            entry.Text = string.Empty;
            return;
        }

        if (valor is < 0.1 or > 10)
        {
            await DisplayAlert("Error", "Ingrese un valor entre 0.1 y 10.", "Aceptar");
            entry.Text = string.Empty;
            return;
        }

    }

    // Calcular Nota Parcial 1
    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entrySeguimiento1.Text) || string.IsNullOrWhiteSpace(entryExamen1.Text))
        {
            await DisplayAlert("Advertencia", "Debe ingresar todas las notas del Parcial 1.", "Aceptar");
            return;
        }

        if (double.TryParse(entrySeguimiento1.Text, out double seg1) &&
            double.TryParse(entryExamen1.Text, out double ex1))
        {
            double nota1 = (seg1 * 0.3) + (ex1 * 0.2);
            entryNotaFinal.Text = nota1.ToString("0.00");
        }
    }

    // Calcular Nota Parcial 2
    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entrySeguimiento2.Text) || string.IsNullOrWhiteSpace(entryExamen2.Text))
        {
            await DisplayAlert("Advertencia", "Debe ingresar todas las notas del Parcial 2.", "Aceptar");
            return;
        }

        if (double.TryParse(entrySeguimiento2.Text, out double seg2) &&
            double.TryParse(entryExamen2.Text, out double ex2))
        {
            double nota2 = (seg2 * 0.3) + (ex2 * 0.2);
            entryNotaFinal2.Text = nota2.ToString("0.00");
        }
    }

    // Calcular Promedio Final
    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryNotaFinal.Text) || string.IsNullOrWhiteSpace(entryNotaFinal2.Text))
        {
            await DisplayAlert("Advertencia", "Debe calcular ambos parciales antes del promedio.", "Aceptar");
            return;
        }

        bool parsed1 = double.TryParse(entryNotaFinal.Text, out double nota1);
        bool parsed2 = double.TryParse(entryNotaFinal2.Text, out double nota2);

        if (!parsed1 || !parsed2)
        {
            await DisplayAlert("Error", "Las notas parciales no son números válidos.", "Aceptar");
            return;
        }

        double promedio = (nota1 + nota2);
        entryPromedioFinal.Text = promedio.ToString("0.00");

        if (promedio >= 0.1 && promedio <= 4.9)
            await DisplayAlert("Resultado Final", "REEPROBADO", "Aceptar");
        else if (promedio >= 5.0 && promedio <= 6.9)
            await DisplayAlert("Resultado Final", "COMPLEMENTARIO", "Aceptar");
        else if (promedio >= 7.0 && promedio <= 10.0)
            await DisplayAlert("Resultado Final", "APROBADO", "Aceptar");
        else
            await DisplayAlert("Error", "El promedio calculado está fuera del rango permitido (0.1 - 10).", "Aceptar");
    }

    // Botón opcional para cerrar sesión
    private async void btnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        bool salir = await DisplayAlert("Cerrar Sesión", "¿Desea cerrar la sesión actual?", "Sí", "No");
        if (salir)
        {
            await Navigation.PopToRootAsync();
        }
    }

}