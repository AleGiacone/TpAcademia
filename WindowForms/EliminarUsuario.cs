using ApiClients;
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
    public partial class EliminarUsuario : Form
    {
        private UsuarioApiClient _ApiClient;
        public EliminarUsuario()
        {
            InitializeComponent();
            _ApiClient = new UsuarioApiClient();
        }

        private async void BtnEliminarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(inputIdUsuario.Text))
                {
                    MessageBox.Show("Por favor, ingrese el ID del usuario a eliminar.", "Campo requerido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    inputIdUsuario.Focus();
                    return;
                }

                
                if (!int.TryParse(inputIdUsuario.Text.Trim(), out int idUsuario))
                {
                    MessageBox.Show("Por favor, ingrese un ID válido (número entero).", "ID inválido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    inputIdUsuario.Focus();
                    inputIdUsuario.SelectAll();
                    return;
                }

                
                var confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea eliminar el usuario con ID {idUsuario}?\n\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );
                if (confirmResult != DialogResult.Yes)
                {
                    return;
                }

                
                btnEliminarUsuario.Enabled = false;
                btnEliminarUsuario.Text = "Eliminando...";

                
                var usuarioEliminado = await _ApiClient.DeleteUsuarioAsync(idUsuario);

                if (usuarioEliminado)
                {
                    MessageBox.Show($"Usuario con ID {idUsuario} eliminado exitosamente.", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    inputIdUsuario.Clear();
                    inputIdUsuario.Focus();
                }
                else
                {
                    MessageBox.Show($"No se encontró un usuario con ID {idUsuario}.", "Usuario no encontrado",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
                btnEliminarUsuario.Enabled = true;
                btnEliminarUsuario.Text = "Eliminar"; 
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
