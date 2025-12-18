using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AgendaContactos
{
    public class ContactoDAL
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=AgendaDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;";

        // Método para insertar un nuevo contacto
        public bool InsertarContacto(string nombre, string telefono, string direccion,
                                     string instagram, string facebook, string linkedin)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Contactos (Nombre, Telefono, Direccion, Instagram, Facebook, LinkedIn) 
                                   VALUES (@Nombre, @Telefono, @Direccion, @Instagram, @Facebook, @LinkedIn)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(direccion) ? (object)DBNull.Value : direccion);
                    cmd.Parameters.AddWithValue("@Instagram", string.IsNullOrEmpty(instagram) ? (object)DBNull.Value : instagram);
                    cmd.Parameters.AddWithValue("@Facebook", string.IsNullOrEmpty(facebook) ? (object)DBNull.Value : facebook);
                    cmd.Parameters.AddWithValue("@LinkedIn", string.IsNullOrEmpty(linkedin) ? (object)DBNull.Value : linkedin);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar contacto: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para obtener todos los contactos
        public DataTable ObtenerContactos()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, Nombre, Telefono, Direccion, Instagram, Facebook, LinkedIn FROM Contactos ORDER BY Nombre";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener contactos: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        // Método para actualizar un contacto existente
        public bool ActualizarContacto(int id, string nombre, string telefono, string direccion,
                                       string instagram, string facebook, string linkedin)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Contactos 
                                   SET Nombre=@Nombre, Telefono=@Telefono, Direccion=@Direccion, 
                                       Instagram=@Instagram, Facebook=@Facebook, LinkedIn=@LinkedIn 
                                   WHERE Id=@Id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(direccion) ? (object)DBNull.Value : direccion);
                    cmd.Parameters.AddWithValue("@Instagram", string.IsNullOrEmpty(instagram) ? (object)DBNull.Value : instagram);
                    cmd.Parameters.AddWithValue("@Facebook", string.IsNullOrEmpty(facebook) ? (object)DBNull.Value : facebook);
                    cmd.Parameters.AddWithValue("@LinkedIn", string.IsNullOrEmpty(linkedin) ? (object)DBNull.Value : linkedin);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar contacto: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para eliminar un contacto
        public bool EliminarContacto(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Contactos WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar contacto: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para buscar contactos por nombre o teléfono
        public DataTable BuscarContactos(string criterio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT Id, Nombre, Telefono, Direccion, Instagram, Facebook, LinkedIn 
                                   FROM Contactos 
                                   WHERE Nombre LIKE @Criterio OR Telefono LIKE @Criterio 
                                   ORDER BY Nombre";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Criterio", "%" + criterio + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar contactos: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }
    }
}