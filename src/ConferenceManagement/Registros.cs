using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace TP3
{
    public partial class Registros : Form
    {
        public Registros()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!(cbArts.SelectedValue is short idArticulo) ||
                !(cbCongresos.SelectedValue is short idCongreso))
            {
                MessageBox.Show("Selecciona un artículo y un congreso.");
                return;
            }

            string ponente = txNombre.Text.Trim();
            string horario = txHorario.Text.Trim();
            string[] horas = horario.Split('-');
            if (ponente.Length == 0 || ponente.Length > 40 ||
                horas.Length > 2 ||
                Array.Exists(horas, hora => !DateTime.TryParseExact(
                    hora.Trim(), "HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out _)))
            {
                MessageBox.Show("Escribe un ponente de hasta 40 caracteres y un horario HH:mm o HH:mm-HH:mm.");
                return;
            }

            try
            {
                GuardarPresentacion(idArticulo, idCongreso, ponente, dateTimePicker1.Value.Date, horario);
                MessageBox.Show("Alta efectuada correctamente.");
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show("El artículo ya está registrado en este congreso.");
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo guardar la presentación. Revisa la conexión a SQL Server.");
            }
        }

        internal static void GuardarPresentacion(short idArticulo, short idCongreso,
            string ponente, DateTime fecha, string horario)
        {
            const string consulta = @"INSERT INTO dbo.Presenta
                (idArt, idCon, nombreExpositor, fecha, horario)
                VALUES (@idArt, @idCon, @ponente, @fecha, @horario);";

            using (var conexion = new SqlConnection(Properties.Settings.Default.SistemaCongresosConnectionString))
            using (var comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.Add("@idArt", SqlDbType.SmallInt).Value = idArticulo;
                comando.Parameters.Add("@idCon", SqlDbType.SmallInt).Value = idCongreso;
                comando.Parameters.Add("@ponente", SqlDbType.Char, 40).Value = ponente;
                comando.Parameters.Add("@fecha", SqlDbType.Date).Value = fecha;
                comando.Parameters.Add("@horario", SqlDbType.Char, 30).Value = horario;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        private void Registros_Load(object sender, EventArgs e)
        {
            var articulos = new DataSet();
            Comunes.ConsultaDatos("SELECT idArt, RTRIM(nombre) AS nombre FROM dbo.[Artículo]", articulos, "Artículo");
            cbArts.DisplayMember = "nombre";
            cbArts.ValueMember = "idArt";
            cbArts.DataSource = articulos.Tables["Artículo"];

            var congresos = new DataSet();
            Comunes.ConsultaDatos("SELECT idCon, RTRIM(nomCon) AS nomCon FROM dbo.Congreso", congresos, "Congreso");
            cbCongresos.DisplayMember = "nomCon";
            cbCongresos.ValueMember = "idCon";
            cbCongresos.DataSource = congresos.Tables["Congreso"];
        }
    }
}
