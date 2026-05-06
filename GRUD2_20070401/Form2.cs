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
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private SqlDataAdapter da;
        private SqlDataReader dr;
        private string sCn;
        public Form2()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();

            sCn = cn.cadena;

            conn = new SqlConnection(sCn);

            conn.Open();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {        try
                {
                    string insertar;

                    insertar = "INSERT INTO Materia ";
                    insertar += "(CodigoMateria, NombreMateria, UV, Prerequisitos) ";

                    insertar += "VALUES ";
                    insertar += "(@codigo, @nombre, @uv, @pre)";

                    insert1 = new SqlCommand(insertar, conn);

                    insert1.Parameters.Add(new SqlParameter("@codigo", SqlDbType.Char));
                    insert1.Parameters["@codigo"].Value = txtCodigoMateria.Text;

                    insert1.Parameters.Add(new SqlParameter("@nombre", SqlDbType.VarChar));
                    insert1.Parameters["@nombre"].Value = txtNombreMateria.Text;

                    insert1.Parameters.Add(new SqlParameter("@uv", SqlDbType.Int));
                    insert1.Parameters["@uv"].Value = txtUV.Text;

                    insert1.Parameters.Add(new SqlParameter("@pre", SqlDbType.VarChar));
                    insert1.Parameters["@pre"].Value = txtPrerequisitos.Text;

                    insert1.ExecuteNonQuery();

                    MessageBox.Show("Materia agregada");

                    limpiar();
                }
                catch
                {
                    MessageBox.Show("Error al insertar");
                }
            }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
                string consulta;

                consulta = "SELECT * FROM Materia ";
                consulta += "WHERE CodigoMateria='" + txtCodigoMateria.Text + "'";

                da = new SqlDataAdapter(consulta, conn);

                dr = da.SelectCommand.ExecuteReader();

                while (dr.Read())
                {
                    txtNombreMateria.Text = dr["NombreMateria"].ToString().Trim();
                    txtUV.Text = dr["UV"].ToString().Trim();
                    txtPrerequisitos.Text = dr["Prerequisitos"].ToString().Trim();
                }

                if (dr != null)
                {
                    MessageBox.Show("Materia encontrada");
                    dr.Close();
                }
            }

        private void btnModificar_Click(object sender, EventArgs e)
        {
                string actualizar;

                actualizar = "UPDATE Materia SET ";

                actualizar += "NombreMateria='" + txtNombreMateria.Text + "', ";

                actualizar += "UV='" + txtUV.Text + "', ";

                actualizar += "Prerequisitos='" + txtPrerequisitos.Text + "' ";

                actualizar += "WHERE CodigoMateria='" + txtCodigoMateria.Text + "'";

                SqlCommand cmd = new SqlCommand(actualizar, conn);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Materia modificada");

                limpiar();
            }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
                string eliminar;

                eliminar = "DELETE FROM Materia ";
                eliminar += "WHERE CodigoMateria='" + txtCodigoMateria.Text + "'";

                SqlCommand cmd = new SqlCommand(eliminar, conn);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Materia eliminada");

                limpiar();
            }
        private void limpiar()
        {
            txtCodigoMateria.Text = "";
            txtNombreMateria.Text = "";
            txtUV.Text = "";
            txtPrerequisitos.Text = "";
        }
    }
   }
    
    
    

