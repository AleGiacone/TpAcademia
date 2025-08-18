using ApiClients;
using DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowForms
{
    public partial class crearUsuario : Form
    {
        public crearUsuario()
        {
            InitializeComponent();
        }

        private async void BtnCrearUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombreInput.Text) ||
                    string.IsNullOrWhiteSpace(apellidoInput.Text) ||
                    string.IsNullOrWhiteSpace(legajoInput.Text) ||
                    string.IsNullOrWhiteSpace(passwordInput.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos requeridos",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int.TryParse(legajoInput.Text.Trim(), out int legajo);

                var nuevoUsuario = new UsuarioDTO
                {
                    Nombre = nombreInput.Text.Trim(),
                    Apellido = apellidoInput.Text.Trim(),
                    Legajo = legajo,
                    Password = passwordInput.Text.Trim()
                };

                btnAgregar.Enabled = false;
                btnAgregar.Text = "Creando...";

                var usuarioApiClient = new UsuarioApiClient();

                var usuarioCreado = await usuarioApiClient.CreateUsuarioAsync(nuevoUsuario);

                MessageBox.Show($"Usuario creado exitosamente.\nID: {usuarioCreado.Id}", "Éxito",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAgregar.Enabled = true;
                btnAgregar.Text = "Agregar";
            }
        }
    }


}
