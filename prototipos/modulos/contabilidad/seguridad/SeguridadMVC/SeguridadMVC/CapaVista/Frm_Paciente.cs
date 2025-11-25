using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Vista_Contabilidad
{
    public partial class Frm_Paciente : Form
    {
        private Timer timerBotones; // 🔹 temporizador para vigilar los botones
        public Frm_Paciente()

        {
            InitializeComponent();

            // ==============================
            // Configuración del DataGridView
            // ==============================
            Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView config = new Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView
            {
                Ancho = 1100,
                Alto = 200,
                PosX = 10,
                PosY = 300,
                ColorFondo = Color.AliceBlue,
                TipoScrollBars = ScrollBars.Both,
                Nombre = "dgv_empleados"
            };

            string[] columnas =
            {
                "tbl_paciente",
                "pk_idPaciente",
                "nombrePaciente",
                "apellidoPaciente",
                "fechaNacimientoPaciente",
                "sexoPaciente",
                "direccionPaciente",
                "telefonoPaciente",
                "estadoPaciente"
            };

            string[] sEtiquetas =
            {
                "id",
                "Nombre",
                "Apellido",
                "Fecha",
                "Sexo",
                "Direccion",
                "Telefono",
                "Estado"
            };

            int id_aplicacion = 999;
            int id_Modulo = 10;
            navegador1.IPkId_Aplicacion = id_aplicacion;
            navegador1.IPkId_Modulo = id_Modulo;
            navegador1.configurarDataGridView(config);
            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.SEtiquetas = sEtiquetas;
            navegador1.mostrarDatos();

            ActivarBotonesInternos(navegador1);

            // ==============================
            // 🔁 Crear un temporizador que re-activa botones cada 0.5 segundos
            // ==============================
            timerBotones = new Timer();
            timerBotones.Interval = 500; // medio segundo
            timerBotones.Tick += (s, e) => ActivarBotonesInternos(navegador1);
            timerBotones.Start();

        }

        // ======================================================
        // Función recursiva para habilitar botones dentro del navegador

        public void ActivarBotonesInternos(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is Button btn)
                    btn.Enabled = true;
                else if (c.HasChildren)
                    ActivarBotonesInternos(c);
            }
        }



    }

}
