namespace WindowForms
{
    partial class Inicio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            menuStrip1 = new MenuStrip();
            usuariosMenu = new ToolStripMenuItem();
            listarUsuario = new ToolStripMenuItem();
            crearUsuario = new ToolStripMenuItem();
            modificarUsuario = new ToolStripMenuItem();
            eliminarUsuario = new ToolStripMenuItem();
            cursosMenu = new ToolStripMenuItem();
            listarCurso = new ToolStripMenuItem();
            crearCurso = new ToolStripMenuItem();
            modificarCurso = new ToolStripMenuItem();
            eliminarCurso = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 382);
            dataGridView1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { usuariosMenu, cursosMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // usuariosMenu
            // 
            usuariosMenu.DropDownItems.AddRange(new ToolStripItem[] { listarUsuario, crearUsuario, modificarUsuario, eliminarUsuario });
            usuariosMenu.Name = "usuariosMenu";
            usuariosMenu.Size = new Size(64, 20);
            usuariosMenu.Text = "Usuarios";
            // 
            // listarUsuario
            // 
            listarUsuario.Name = "listarUsuario";
            listarUsuario.Size = new Size(180, 22);
            listarUsuario.Text = "Listar";
            listarUsuario.Click += btnListarUsuario_Click;
            // 
            // crearUsuario
            // 
            crearUsuario.Name = "crearUsuario";
            crearUsuario.Size = new Size(180, 22);
            crearUsuario.Text = "Crear";
            crearUsuario.Click += btnCrearUsuario_Click;
            // 
            // modificarUsuario
            // 
            modificarUsuario.Name = "modificarUsuario";
            modificarUsuario.Size = new Size(180, 22);
            modificarUsuario.Text = "Modificar";
            modificarUsuario.Click += BtnModificarUsuario_Click;
            // 
            // eliminarUsuario
            // 
            eliminarUsuario.Name = "eliminarUsuario";
            eliminarUsuario.Size = new Size(180, 22);
            eliminarUsuario.Text = "Eliminar";
            eliminarUsuario.Click += btnEliminarUsuario_Click;
            // 
            // cursosMenu
            // 
            cursosMenu.DropDownItems.AddRange(new ToolStripItem[] { listarCurso, crearCurso, modificarCurso, eliminarCurso });
            cursosMenu.Name = "cursosMenu";
            cursosMenu.Size = new Size(55, 20);
            cursosMenu.Text = "Cursos";
            // 
            // listarCurso
            // 
            listarCurso.Name = "listarCurso";
            listarCurso.Size = new Size(180, 22);
            listarCurso.Text = "Listar";
            listarCurso.Click += BtnListarCurso_Click;
            // 
            // crearCurso
            // 
            crearCurso.Name = "crearCurso";
            crearCurso.Size = new Size(180, 22);
            crearCurso.Text = "Crear";
            crearCurso.Click += BtnCrearCurso_Click;
            // 
            // modificarCurso
            // 
            modificarCurso.Name = "modificarCurso";
            modificarCurso.Size = new Size(180, 22);
            modificarCurso.Text = "Modificar";
            modificarCurso.Click += BtnModificarCurso_Click;
            // 
            // eliminarCurso
            // 
            eliminarCurso.Name = "eliminarCurso";
            eliminarCurso.Size = new Size(180, 22);
            eliminarCurso.Text = "Eliminar";
            eliminarCurso.Click += BtnEliminarCurso_Click;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Inicio";
            Text = "l";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem usuariosMenu;
        private ToolStripMenuItem listarUsuario;
        private ToolStripMenuItem crearUsuario;
        private ToolStripMenuItem modificarUsuario;
        private ToolStripMenuItem eliminarUsuario;
        private ToolStripMenuItem cursosMenu;
        private ToolStripMenuItem listarCurso;
        private ToolStripMenuItem crearCurso;
        private ToolStripMenuItem modificarCurso;
        private ToolStripMenuItem eliminarCurso;
    }
}
