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
    public partial class crearCurso : Form
    {
        public crearCurso()
        {
            InitializeComponent();
        }

        private async void BtnCrearCurso_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(descripcionInput.Text) ||
                    string.IsNullOrWhiteSpace(idCursoInput.Text))

                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Campos requeridos",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int.TryParse(idCursoInput.Text.Trim(), out int legajo);

                var nuevoCurso = new CursoDTO
                {
                    Descripcion = descripcionInput.Text.Trim(),
                    IdMateria = legajo
                };

                btnCrearCurso.Enabled = false;
                btnCrearCurso.Text = "Creando...";

                var cursoApiClient = new CursoApiClient();

                var cursoCreado = await cursoApiClient.CreateCursoAsync(nuevoCurso);

                MessageBox.Show($"Usuario creado exitosamente.\nID: {cursoCreado.IdCurso}", "Éxito",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCrearCurso.Enabled = true;
                btnCrearCurso.Text = "Agregar";
            }
        }
    }
}