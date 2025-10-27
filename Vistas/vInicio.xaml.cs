namespace OtacoT2.Vistas
{
    public partial class vInicio : ContentPage
    {
        private string usuarioActual;

        
        public vInicio(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            lblBienvenida.Text = $"Bienvenido, {usuarioActual}";
        }

        
        public vInicio()
        {
            InitializeComponent();
        }

        private async void CalcularNotas_Clicked(object sender, EventArgs e)
        {
            if (pickerEstudiante.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Seleccione un estudiante", "OK");
                return;
            }

            if (!ValidarNota(seguimiento1.Text) || !ValidarNota(examen1.Text) ||
                !ValidarNota(seguimiento2.Text) || !ValidarNota(examen2.Text))
            {
                await DisplayAlert("Error", "Ingrese notas válidas entre 0 y 10", "OK");
                return;
            }

            double s1 = double.Parse(seguimiento1.Text);
            double e1 = double.Parse(examen1.Text);
            double s2 = double.Parse(seguimiento2.Text);
            double e2 = double.Parse(examen2.Text);

            double parcial1 = (s1 * 0.3) + (e1 * 0.2);
            double parcial2 = (s2 * 0.3) + (e2 * 0.2);
            double notaFinalCalc = parcial1 + parcial2;

            string estado = notaFinalCalc >= 7 ? "Aprobado" :
                            notaFinalCalc >= 5 ? "Complementario" : "Reprobado";

            notaParcial1.Text = $"Nota PARCIAL 1: {parcial1:F2}";
            notaParcial2.Text = $"Nota PARCIAL 2: {parcial2:F2}";
            notaFinal.Text = $"NOTA FINAL: {notaFinalCalc:F2}";

            string mensaje = $"Nombre: {pickerEstudiante.SelectedItem}\n" +
                             $"Fecha: {fechaPicker.Date:dd/MM/yyyy}\n" +
                             $"Nota Parcial 1: {parcial1:F2}\n" +
                             $"Nota Parcial 2: {parcial2:F2}\n" +
                             $"Nota Final: {notaFinalCalc:F2}\n" +
                             $"Estado: {estado}";

            await DisplayAlert("Resultado Final", mensaje, "Cerrar");
        }

        private bool ValidarNota(string texto)
        {
            if (double.TryParse(texto, out double valor))
                return valor >= 0 && valor <= 10;
            return false;
        }

        private void OnEstudianteSeleccionado(object sender, EventArgs e)
        {
            if (pickerEstudiante.SelectedIndex != -1)
            {
                string nombre = pickerEstudiante.SelectedItem.ToString();
                lblEstudianteSeleccionado.Text = $"Estudiante seleccionado: {nombre}";
            }
            else
            {
                lblEstudianteSeleccionado.Text = "Ningún estudiante seleccionado";
            }
        }
    }
}
