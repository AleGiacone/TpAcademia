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

namespace WindowForms
{
    public partial class editarCurso : Form
    {
        private CursoApiClient _cursoApiClient = new CursoApiClient();
        public editarCurso()
        {
            InitializeComponent();
            _cursoApiClient = new CursoApiClient();
        }

        private async void BtnBuscarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idCursoInput.Text))
                {
                    MessageBox.Show("Por favor, ingrese un ID de un Curso.", "ID requerido",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idCursoInput.Focus();
                    return;
                }

                if (!int.TryParse(idCursoInput.Text.Trim(), out int cursoId))
                {
                    MessageBox.Show("Por favor, ingrese un ID de un curso válido (número entero).",
                                  "ID inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idCursoInput.Focus();
                    idCursoInput.SelectAll();
                    return;
                }


                var curso = await _cursoApiClient.GetCursoAsync(cursoId);

                if (curso != null)
                {
                    descripcionInput.Text = curso.Descripcion;
                    idMateriaInput.Text = curso.IdMateria.ToString();



                    MessageBox.Show("Curso encontrado y cargado exitosamente.", "Curso encontrado",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún curso con ID: {cursoId}",
                                  "Curso no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnEditarCurso.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar usuario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnEditarCurso.Enabled = false;
            }
            finally
            {
                btnEditarCurso.Enabled = true;
                btnEditarCurso.Text = "Buscar";
            }
        }

        private async void BtnEditarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(idCursoInput.Text.Trim(), out int cursoId))
                {
                    MessageBox.Show("Primero debe buscar un curso válido.", "curso no seleccionado",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(descripcionInput.Text) ||
                    string.IsNullOrWhiteSpace(idMateriaInput.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos antes de modificar.",
                                  "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea modificar el curso con ID {cursoId}?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                {
                    return;
                }

                var cursoModificado = new CursoDTO
                {
                    Descripcion = descripcionInput.Text.Trim(),
                    IdMateria = Int32.Parse(idMateriaInput.Text.Trim())

                };

                btnEditarCurso.Enabled = false;
                btnEditarCurso.Text = "Modificando...";

                Debug.WriteLine(cursoModificado);

                var usuarioActualizado = await _cursoApiClient.UpdateCursoAsync(cursoId, cursoModificado);

                MessageBox.Show($"Usuario modificado exitosamente.\nID: {usuarioActualizado.IdCurso}",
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
                btnEditarCurso.Enabled = true;
                btnEditarCurso.Text = "Modificar";
            }
        }
        

    }
}
