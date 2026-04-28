using System.Text.RegularExpressions;

namespace CardenasS1.Views;

public partial class Vhome : ContentPage
{
	public Vhome()
	{
		InitializeComponent();
	}

    private async void BtnEnviar_Clicked(object sender, EventArgs e)
    {
        string cedula = txtCedula.Text;
        string apellidoPaterno = txtApellidoPaterno.Text;
        string apellidoMaterno = txtApellidoMaterno.Text;
        string nombres = txtNombres.Text;
        string telefono = txtTelefono.Text;
        string correo = txtCorreo.Text;
        string confirmarCorreo = txtConfirmarCorreo.Text;

        if (string.IsNullOrWhiteSpace(cedula) ||
            string.IsNullOrWhiteSpace(apellidoPaterno) ||
            string.IsNullOrWhiteSpace(apellidoMaterno) ||
            string.IsNullOrWhiteSpace(nombres) ||
            string.IsNullOrWhiteSpace(telefono) ||
            string.IsNullOrWhiteSpace(correo) ||
            string.IsNullOrWhiteSpace(confirmarCorreo) ||
            pickerCarrera.SelectedIndex == -1 ||
            pickerModalidad.SelectedIndex == -1 ||
            pickerCampus.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Debe llenar todos los campos", "OK");
            return;
        }

        if (!cedula.All(char.IsDigit))
        {
            await DisplayAlert("Error", "La cédula debe contener solo números", "OK");
            return;
        }

        if (!telefono.All(char.IsDigit))
        {
            await DisplayAlert("Error", "El teléfono debe contener solo números", "OK");
            return;
        }

        if (!SoloLetras(apellidoPaterno) ||
            !SoloLetras(apellidoMaterno) ||
            !SoloLetras(nombres))
        {
            await DisplayAlert("Error", "Los nombres y apellidos deben contener solo letras", "OK");
            return;
        }

        if (correo != confirmarCorreo)
        {
            await DisplayAlert("Error", "Los correos no coinciden", "OK");
            return;
        }

        string carrera = pickerCarrera.SelectedItem.ToString();
        string modalidad = pickerModalidad.SelectedItem.ToString();
        string campus = pickerCampus.SelectedItem.ToString();

        string datos =
            "FASE A - GRADO\n" +
            "Formulario de registro\n\n" +
            "Cédula: " + cedula + "\n" +
            "Apellido paterno: " + apellidoPaterno + "\n" +
            "Apellido materno: " + apellidoMaterno + "\n" +
            "Nombres completos: " + nombres + "\n" +
            "Teléfono personal: " + telefono + "\n" +
            "Correo personal: " + correo + "\n" +
            "Carrera: " + carrera + "\n" +
            "Modalidad: " + modalidad + "\n" +
            "Campus: " + campus;

        string ruta = Path.Combine(FileSystem.AppDataDirectory, "inscripcion2026.txt");

        File.WriteAllText(ruta, datos);

        await DisplayAlert(
            "Guardada la informacion",
            "Datos guardados correctamente en:\n" + ruta,
            "Listo"
        );
    }

    private bool SoloLetras(string texto)
    {
        return Regex.IsMatch(texto, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
    }
}