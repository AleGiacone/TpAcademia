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
    public partial class eliminarCurso : Form
    {
        private CursoApiClient _CursoApiClient;
        public eliminarCurso()
        {
            InitializeComponent();
            _CursoApiClient = new CursoApiClient();
        }

        private async void btnEliminarCurso_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(idCursoInput.Text))
                {
                    MessageBox.Show("Por favor, ingrese el ID del usuario a eliminar.", "Campo requerido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idCursoInput.Focus();
                    return;
                }


                if (!int.TryParse(idCursoInput.Text.Trim(), out int idCurso))
                {
                    MessageBox.Show("Por favor, ingrese un ID válido (número entero).", "ID inválido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idCursoInput.Focus();
                    idCursoInput.SelectAll();
                    return;
                }


                var confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea eliminar el usuario con ID {idCurso}?\n\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );
                if (confirmResult != DialogResult.Yes)
                {
                    return;
                }


                btnEliminarCurso.Enabled = false;
                btnEliminarCurso.Text = "Eliminando...";


                var usuarioEliminado = await _CursoApiClient.DeleteCursoAsync(idCurso);

                if (usuarioEliminado)
                {
                    MessageBox.Show($"Usuario con ID {idCurso} eliminado exitosamente.", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);


                    idCursoInput.Clear();
                    idCursoInput.Focus();
                }
                else
                {
                    MessageBox.Show($"No se encontró un usuario con ID {idCurso}.", "Usuario no encontrado",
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

                btnEliminarCurso.Enabled = true;
                btnEliminarCurso.Text = "Eliminar";
            }
        }
    }
    
}
