using System.Net.Http;
using System.Text.Json;
using DTOs;
using ApiClients;

namespace WindowForms
{
    public partial class Inicio : Form
    {
        private UsuarioApiClient _apiClient;
        private CursoApiClient _cursoApiClient;
        public Inicio()
        {
            InitializeComponent();
            _apiClient = new UsuarioApiClient();
            _cursoApiClient = new CursoApiClient();
        }


        private async void btnListarUsuario_Click(object sender, EventArgs e)
        {
            try
            {

                var usuarios = await _apiClient.GetAllUsuariosAsync();


                dataGridView1.DataSource = usuarios;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            try
            {

                crearUsuario crearUsuarioForm = new crearUsuario();

                crearUsuarioForm.ShowDialog();

                btnListarUsuario_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear usuario: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModificarUsuario_Click(object sender, EventArgs e)
        {
            try
            {

                editarUsuario modificarUsuarioForm = new editarUsuario();
                modificarUsuarioForm.ShowDialog();
                btnListarUsuario_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar usuario: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                EliminarUsuario eliminarUsuarioForm = new EliminarUsuario();
                eliminarUsuarioForm.ShowDialog();
                btnListarUsuario_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar usuario: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnListarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                //Mirar que no devuelven bien los cursos
                var cursos = await _cursoApiClient.GetAllCursosASync();


                dataGridView1.DataSource = cursos;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cursos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCrearCurso_Click(object sender, EventArgs e)
        {
            try
            {
                var crearCursoForm = new crearCurso();
                crearCursoForm.ShowDialog();

                // Refrescar la lista después de crear
                BtnListarCurso_Click(sender, e);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear curso: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnModificarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                var editarCursoForm = new editarCurso();
                editarCursoForm.ShowDialog();

                // Refrescar la lista después de modificar
                BtnListarCurso_Click(sender, e);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar curso: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnEliminarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                var eliminarCursoForm = new eliminarCurso();
                eliminarCursoForm.ShowDialog();
                // Refrescar la lista después de eliminar
                BtnListarCurso_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar curso: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}