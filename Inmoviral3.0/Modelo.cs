using MySql.Data.MySqlClient;
using System; // <-- Añadido por si acaso

namespace Inmoviral3._0
{
    internal class Modelo
    {
        // MÉTODO PRIVADO PARA CREAR LA CONEXIÓN DIRECTAMENTE AQUÍ
        private MySqlConnection CrearConexionDirecta()
        {
            string servidor = "localhost";
            string puerto = "3306";
            string usuario = "root";
            string password = "1234";
            string bd = "inmoviraldb";

            string cadenaConexion = $"server={servidor};port={puerto};user id={usuario};password={password};database={bd};";
            return new MySqlConnection(cadenaConexion);
        }

        public int registro(Usuarios usuario)
        {
            using (MySqlConnection miConexion = CrearConexionDirecta())
            {
                miConexion.Open();
                string sql = "INSERT INTO usuarios (usuario, password, nombre, apellidos, correo_electronico, telefono, id_tipo) " +
                             "VALUES (@usuario, @password, @nombre, @apellidos, @correo_electronico, @telefono, @id_tipo)";

                MySqlCommand comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@usuario", usuario.Usuario);
                comando.Parameters.AddWithValue("@password", usuario.Password);
                comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
                comando.Parameters.AddWithValue("@apellidos", usuario.Apellidos);
                comando.Parameters.AddWithValue("@correo_electronico", usuario.CorreoElectronico);
                comando.Parameters.AddWithValue("@telefono", usuario.Telefono);
                comando.Parameters.AddWithValue("@id_tipo", 2); // 2 = Usuario normal
                int resultado = comando.ExecuteNonQuery();
                return resultado;
            }
        }

        public Usuarios porUsuario(string usuario)
        {
            using (MySqlConnection miConexion = CrearConexionDirecta())
            {
                miConexion.Open();
                string sql = "SELECT id, usuario, password, nombre, id_tipo FROM usuarios WHERE usuario = @usuario";
                MySqlCommand comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@usuario", usuario);
                MySqlDataReader reader = comando.ExecuteReader();

                Usuarios usr = null;
                if (reader.Read())
                {
                    usr = new Usuarios();
                    usr.Id = int.Parse(reader["id"].ToString());
                    usr.Usuario = reader["usuario"].ToString();
                    usr.Password = reader["password"].ToString();
                    usr.Nombre = reader["nombre"].ToString();
                    usr.Id_tipo = int.Parse(reader["id_tipo"].ToString());
                }
                return usr;
            }
        }

        public bool existeUsuario(string usuario)
        {
            using (MySqlConnection miConexion = CrearConexionDirecta())
            {
                miConexion.Open();
                string sql = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";
                MySqlCommand comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@usuario", usuario);
                long count = (long)comando.ExecuteScalar();
                return count > 0;
            }
        }

        // --- CORREGIDO: Inserta en 'publicaciones' como Borrador ---
        public int GuardarSeleccionTipo(int idUsuario, string tipoPropiedad)
        {
            using (MySqlConnection miConexion = CrearConexionDirecta())
            {
                miConexion.Open();
                // Asumimos que la tabla se llama 'publicaciones' y tiene 'Estatus'
                string sql = "INSERT INTO publicaciones (id_usuario, tipo_propiedad, Estatus) VALUES (@idUsuario, @tipoPropiedad, 'Borrador')";
                MySqlCommand comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@idUsuario", idUsuario);
                comando.Parameters.AddWithValue("@tipoPropiedad", tipoPropiedad);
                comando.ExecuteNonQuery();
                return (int)comando.LastInsertedId; // Devuelve el ID de la nueva fila
            }
        }

        // --- CORREGIDO: Actualiza en 'publicaciones' ---
        public int ActualizarOperacionBorrador(int idBorrador, string operacion)
        {
            using (MySqlConnection miConexion = CrearConexionDirecta())
            {
                miConexion.Open();
                // Asumimos que la PK se llama 'ID_Publicacion'
                string sql = "UPDATE publicaciones SET operacion = @operacion WHERE ID_Publicacion = @idBorrador";
                MySqlCommand comando = new MySqlCommand(sql, miConexion);
                comando.Parameters.AddWithValue("@operacion", operacion);
                comando.Parameters.AddWithValue("@idBorrador", idBorrador);
                int resultado = comando.ExecuteNonQuery();
                return resultado;
            }
        }

        // --- CORREGIDO: Solo una copia del método ---
        public void ActualizarPropiedadCompleta(int idBorrador, string municipio, string calleNumero,
                                                string numExterior, string colonia,
                                                string cp, string coordenadas, decimal precio)
        {
            // Separa las coordenadas
            string latitud = "";
            string longitud = "";
            if (!string.IsNullOrWhiteSpace(coordenadas))
            {
                var parts = coordenadas.Split(',');
                if (parts.Length == 2)
                {
                    latitud = parts[0].Trim();
                    longitud = parts[1].Trim();
                }
            }

            using (MySqlConnection con = CrearConexionDirecta())
            {
                con.Open();
                string query = @"UPDATE publicaciones 
                                 SET 
                                     Municipio = @Municipio,
                                     Calle = @Calle,
                                     NumExterior = @NumExterior,
                                     Colonia = @Colonia,
                                     CP = @CP,
                                     Latitud = @Latitud,
                                     Longitud = @Longitud,
                                     Precio = @Precio,
                                     Estatus = 'Activa' 
                                 WHERE 
                                     ID_Publicacion = @ID";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", idBorrador);
                    cmd.Parameters.AddWithValue("@Municipio", municipio);
                    cmd.Parameters.AddWithValue("@Calle", calleNumero);
                    cmd.Parameters.AddWithValue("@NumExterior", numExterior);
                    cmd.Parameters.AddWithValue("@Colonia", colonia);
                    cmd.Parameters.AddWithValue("@CP", cp);
                    cmd.Parameters.AddWithValue("@Latitud", latitud);
                    cmd.Parameters.AddWithValue("@Longitud", longitud);
                    cmd.Parameters.AddWithValue("@Precio", precio);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- ¡EL CÓDIGO DUPLICADO DE AQUÍ ABAJO FUE ELIMINADO! ---

    }
}