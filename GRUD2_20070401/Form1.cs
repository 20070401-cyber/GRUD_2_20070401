using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GRUD2_20070401
{
    public partial class Form1 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private string sCn;

        public Form1()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();

            sCn = cn.cadena;

            conn = new SqlConnection(sCn);

            conn.Open();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string insertar;

                insertar = "INSERT INTO Alumno ";
                insertar += "(CodigoAlumno, PrimerNombre, SegundoNombre, ";
                insertar += "PrimerApellido, SegundoApellido, Edad, Direccion) ";

                insertar += "VALUES ";
                insertar += "(@codigo, @pnombre, @snombre, ";
                insertar += "@papellido, @sapellido, @edad, @direccion)";

                insert1 = new SqlCommand(insertar, conn);

                insert1.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Char));
                insert1.Parameters["@codigo"].Value = txtCodigoAlumno.Text;

                insert1.Parameters.Add(new SqlParameter("@pnombre", SqlDbType.VarChar));
                insert1.Parameters["@pnombre"].Value = txtPrimerNombre.Text;

                insert1.Parameters.Add(new SqlParameter("@snombre", SqlDbType.VarChar));
                insert1.Parameters["@snombre"].Value = txtSegundoNombre.Text;

                insert1.Parameters.Add(new SqlParameter("@papellido", SqlDbType.VarChar));
                insert1.Parameters["@papellido"].Value = txtPrimerApellido.Text;

                insert1.Parameters.Add(new SqlParameter("@sapellido", SqlDbType.VarChar));
                insert1.Parameters["@sapellido"].Value = txtSegundoApellido.Text;

                insert1.Parameters.Add(new SqlParameter("@edad", SqlDbType.Int));
                insert1.Parameters["@edad"].Value = txtEdad.Text;

                insert1.Parameters.Add(new SqlParameter("@direccion", SqlDbType.VarChar));
                insert1.Parameters["@direccion"].Value = txtDireccion.Text;

                insert1.ExecuteNonQuery();

                MessageBox.Show("Alumno agregado");

                txtCodigoAlumno.Text = "";
                txtPrimerNombre.Text = "";
                txtSegundoNombre.Text = "";
                txtPrimerApellido.Text = "";
                txtSegundoApellido.Text = "";
                txtEdad.Text = "";
                txtDireccion.Text = "";
            }

            catch
            {
                MessageBox.Show("Error al insertar");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string consulta;

            consulta = "SELECT * FROM Alumno ";
            consulta += "WHERE CodigoAlumno = '" + txtCodigoAlumno.Text + "'";

            da = new SqlDataAdapter(consulta, conn);

            dr = da.SelectCommand.ExecuteReader();

            while (dr.Read())
            {
                txtPrimerNombre.Text = dr["PrimerNombre"].ToString().Trim();
                txtSegundoNombre.Text = dr["SegundoNombre"].ToString().Trim();
                txtPrimerApellido.Text = dr["PrimerApellido"].ToString().Trim();
                txtSegundoApellido.Text = dr["SegundoApellido"].ToString().Trim();
                txtEdad.Text = dr["Edad"].ToString().Trim();
                txtDireccion.Text = dr["Direccion"].ToString().Trim();
            }

            if (dr != null)
            {
                MessageBox.Show("Alumno encontrado");
                dr.Close();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string actualizar;

            actualizar = "UPDATE Alumno SET ";

            actualizar += "PrimerNombre='" + txtPrimerNombre.Text + "', ";

            actualizar += "SegundoNombre='" + txtSegundoNombre.Text + "', ";

            actualizar += "PrimerApellido='" + txtPrimerApellido.Text + "', ";

            actualizar += "SegundoApellido='" + txtSegundoApellido.Text + "', ";

            actualizar += "Edad='" + txtEdad.Text + "', ";

            actualizar += "Direccion='" + txtDireccion.Text + "' ";

            actualizar += "WHERE CodigoAlumno='" + txtCodigoAlumno.Text + "'";

            SqlCommand cmd = new SqlCommand(actualizar, conn);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Alumno modificado");

            limpiar();
        }

        private void btnElimina_Click(object sender, EventArgs e)
        {
            string eliminar;

            eliminar = "DELETE FROM Alumno ";
            eliminar += "WHERE CodigoAlumno='" + txtCodigoAlumno.Text + "'";

            SqlCommand cmd = new SqlCommand(eliminar, conn);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Alumno eliminado");

            limpiar();
        }
            private void limpiar()
            {
                txtCodigoAlumno.Text = "";
                txtPrimerNombre.Text = "";
                txtSegundoNombre.Text = "";
                txtPrimerApellido.Text = "";
                txtSegundoApellido.Text = "";
                txtEdad.Text = "";
                txtDireccion.Text = "";
            }

        private void btnMateria_Click(object sender, EventArgs e)
        {
                Form2 materia = new Form2();

                materia.Show();

                this.Hide();
            }
        }
    }
    




