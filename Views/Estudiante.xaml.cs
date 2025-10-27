using Microsoft.Maui.Controls;

namespace jescobarS3.Views
{
    public partial class Estudiante : ContentPage
    {
        private string usuarioActivo;

        public Estudiante(string usuario)
        {
            InitializeComponent();
            usuarioActivo = usuario;
            lblBienvenida.Text = $"Bienvenido {usuarioActivo}";
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            try
            {
                // Conversión segura de las entradas
                double seg1 = double.TryParse(notaSeg1.Text, out double s1) ? s1 : 0;
                double exam1 = double.TryParse(examen1.Text, out double e1) ? e1 : 0;
                double seg2 = double.TryParse(notaSeg2.Text, out double s2) ? s2 : 0;
                double exam2 = double.TryParse(examen2.Text, out double e2) ? e2 : 0;

                // Calcular sumas ponderadas
                double sumaParcial1 = (seg1 * 0.3) + (exam1 * 0.2);
                double sumaParcial2 = (seg2 * 0.3) + (exam2 * 0.2);

                // Nota final
                double notaFinal = sumaParcial1 + sumaParcial2;

                // Determinar estado
                string estado;
                if (notaFinal >= 7)
                    estado = "Aprobado";
                else if (notaFinal >= 5)
                    estado = "Complementario";
                else
                    estado = "Reprobado";

                // Mostrar resultados en pantalla
                lblParcial1.Text = sumaParcial1.ToString("0.00");
                lblParcial2.Text = sumaParcial2.ToString("0.00");
                lblNotaFinal.Text = notaFinal.ToString("0.00");
                lblEstado.Text = estado;

                // Mostrar en alerta
                DisplayAlert("Resultados",
                    $"Usuario: {usuarioActivo}\n" +
                    $"Fecha: {datePickerFecha.Date.ToShortDateString()}\n\n" +
                    $"Suma Parcial 1 (ponderada): {sumaParcial1:F2}\n" +
                    $"Suma Parcial 2 (ponderada): {sumaParcial2:F2}\n" +
                    $"Nota Final: {notaFinal:F2}\n\n" +
                    $"Estado: {estado}",
                    "OK");
            }
            catch
            {
                DisplayAlert("Error", "Verifique que todas las notas sean numéricas.", "OK");
            }
        }
    }
}


