// EN: Control.cs - CÓDIGO COMPLETO Y CORREGIDO

using System;
using System.Security.Cryptography;
using System.Text;

namespace Inmoviral3._0
{
    internal class Control
    {
        // --- LÓGICA DE REGISTRO COMPLETA (CON NUEVOS CAMPOS) ---
        public string ctrlRegistro(Usuarios usuario)
        {
            Modelo modelo = new Modelo();
            string respuesta = "";

            // Se valida que todos los campos, incluyendo los nuevos, no estén vacíos.
            if (string.IsNullOrEmpty(usuario.Usuario) || string.IsNullOrEmpty(usuario.Password) ||
                string.IsNullOrEmpty(usuario.ConPassword) || string.IsNullOrEmpty(usuario.Nombre) ||
                string.IsNullOrEmpty(usuario.Apellidos) || string.IsNullOrEmpty(usuario.CorreoElectronico) ||
                string.IsNullOrEmpty(usuario.Telefono))
            {
                respuesta = "Todos los campos son obligatorios.";
            }
            else
            {
                // Se verifica que las contraseñas coincidan.
                if (usuario.Password == usuario.ConPassword)
                {
                    // Se verifica que el nombre de usuario no exista ya.
                    if (modelo.existeUsuario(usuario.Usuario))
                    {
                        respuesta = "El nombre de usuario ya existe.";
                    }
                    else
                    {
                        // Si todo está bien, se encripta la contraseña y se registra el usuario.
                        usuario.Password = generarSHA1(usuario.Password);
                        modelo.registro(usuario);
                    }
                }
                else
                {
                    respuesta = "Las contraseñas no coinciden.";
                }
            }
            return respuesta;
        }

        // --- LÓGICA DE LOGIN COMPLETA ---
        public Usuarios ctrlLogin(string usuario, string password)
        {
            Modelo modelo = new Modelo();
            Usuarios datosUsuario = modelo.porUsuario(usuario);

            if (datosUsuario != null)
            {
                // Se compara la contraseña encriptada de la BD con la encriptación de la que el usuario escribió.
                if (datosUsuario.Password != generarSHA1(password))
                {
                    datosUsuario = null; // Si no coinciden, se anula el resultado.
                }
            }
            return datosUsuario; // Se devuelve el usuario si todo fue correcto, o null si algo falló.
        }

        // --- LÓGICA DE ENCRIPTACIÓN COMPLETA (SHA1) ---
        private string generarSHA1(string cadena)
        {
            UTF8Encoding enc = new UTF8Encoding();
            byte[] data = enc.GetBytes(cadena);
            byte[] result;

            using (SHA1 sha = SHA1.Create())
            {
                result = sha.ComputeHash(data);
            }

            StringBuilder sb = new StringBuilder();
            foreach (byte b in result)
            {
                // "x2" asegura que cada byte se convierta en dos caracteres hexadecimales (ej. 0A, FF).
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

    } // <-- ESTA ES LA LLAVE QUE FALTABA PARA CERRAR LA CLASE 'Control'
}