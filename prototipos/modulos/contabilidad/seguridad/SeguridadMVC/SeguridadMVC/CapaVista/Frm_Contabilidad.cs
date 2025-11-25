using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Controlador_Seguridad;
using Capa_Vista_CierreContable;
using Capa_vista;//capa de activo fijo
using Capa_Vista_Estados_Financieros;
using Capa_Vista_Polizas;


namespace Capa_Vista_Contabilidad
{
    public partial class Frm_Contabilidad : Form
    {
        Cls_BitacoraControlador ctrlBitacora = new Cls_BitacoraControlador();
        private Cls_ControladorAsignacionUsuarioAplicacion controladorPermisos = new Cls_ControladorAsignacionUsuarioAplicacion();
        private Cls_Asignacion_Permiso_PerfilControlador controladorPermisosPerfil = new Cls_Asignacion_Permiso_PerfilControlador();
        private int iIChildFormNumber = 0;

        public Frm_Contabilidad()
        {
            InitializeComponent();
        }

        private void Btn_Paciente_Click(object sender, EventArgs e)
        {
            Frm_Paciente paciente = new Frm_Paciente();
            paciente.ShowDialog();

        }
    }
}
