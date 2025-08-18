using ApiClients;
using DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace WindowForms
{
    public partial class editarUsuario : Form
    {
        private UsuarioApiClient _ApiClient;

        public editarUsuario()
        {
            InitializeComponent();
            _ApiClient = new UsuarioApiClient();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void BtnBuscarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idInput.Text))
                {
                    MessageBox.Show("Por favor, ingrese un ID de usuario.", "ID requerido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idInput.Focus();
                    return;
                }

                if (!int.TryParse(idInput.Text.Trim(), out int usuarioId))
                {
                    MessageBox.Show("Por favor, ingrese un ID de usuario válido (número entero).",
                                  "ID inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idInput.Focus();
                    idInput.SelectAll();
                    return;
                }


                var usuario = await _ApiClient.GetUsuarioAsync(usuarioId);

                if (usuario != null)
                {
                    nombreInput.Text = usuario.Nombre;
                    apellidoInput.Text = usuario.Apellido;
                    legajoInput.Text = usuario.Legajo.ToString();
                    passwordInput.Text = usuario.Password;



                    MessageBox.Show("Usuario encontrado y cargado exitosamente.", "Usuario encontrado",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún usuario con ID: {usuarioId}",
                                  "Usuario no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnModificarUsuario.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnModificarUsuario.Enabled = false;
            }
            finally
            {
                buscarUsuario.Enabled = true;
                buscarUsuario.Text = "Buscar";
            }
        }
        private async void BtnModificarUsario_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(idInput.Text.Trim(), out int usuarioId))
                {
                    MessageBox.Show("Primero debe buscar un usuario válido.", "Usuario no seleccionado",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(nombreInput.Text) ||
                    string.IsNullOrWhiteSpace(apellidoInput.Text) ||
                    string.IsNullOrWhiteSpace(legajoInput.Text) ||
                    string.IsNullOrWhiteSpace(passwordInput.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos antes de modificar.",
                                  "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea modificar el usuario con ID {usuarioId}?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                {
                    return;
                }

                var usuarioModificado = new UsuarioDTO
                {
                    Id = usuarioId,
                    Nombre = nombreInput.Text.Trim(),
                    Apellido = apellidoInput.Text.Trim(),
                    Legajo = Int32.Parse(legajoInput.Text.Trim()),
                    Password = passwordInput.Text.Trim()
                };

                btnModificarUsuario.Enabled = false;
                btnModificarUsuario.Text = "Modificando...";
                buscarUsuario.Enabled = false;

                Debug.WriteLine(usuarioModificado);

                var usuarioActualizado = await _ApiClient.UpdateUsuarioAsync(usuarioId, usuarioModificado);

                MessageBox.Show($"Usuario modificado exitosamente.\nID: {usuarioActualizado.Id}",
                               "Modificación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var limpiarResult = MessageBox.Show(
                    "¿Desea limpiar los campos para buscar otro usuario?",
                    "Limpiar campos",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnModificarUsuario.Enabled = true;
                btnModificarUsuario.Text = "Modificar";
                buscarUsuario.Enabled = true;
            }
        }
    } 

    
}
