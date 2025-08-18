namespace WindowForms
{
    partial class editarCurso
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            idCursoInput = new TextBox();
            descripcionInput = new TextBox();
            idMateriaInput = new TextBox();
            btnEditarCurso = new Button();
            btnBuscarCurso = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "ID Curso";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 46);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 1;
            label2.Text = "Descripcion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 78);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 2;
            label3.Text = "ID Materia";
            // 
            // idCursoInput
            // 
            idCursoInput.Location = new Point(103, 15);
            idCursoInput.Name = "idCursoInput";
            idCursoInput.Size = new Size(100, 23);
            idCursoInput.TabIndex = 3;
            // 
            // descripcionInput
            // 
            descripcionInput.Location = new Point(103, 43);
            descripcionInput.Name = "descripcionInput";
            descripcionInput.Size = new Size(100, 23);
            descripcionInput.TabIndex = 4;
            // 
            // idMateriaInput
            // 
            idMateriaInput.Location = new Point(103, 75);
            idMateriaInput.Name = "idMateriaInput";
            idMateriaInput.Size = new Size(100, 23);
            idMateriaInput.TabIndex = 5;
            // 
            // btnEditarCurso
            // 
            btnEditarCurso.Location = new Point(235, 170);
            btnEditarCurso.Name = "btnEditarCurso";
            btnEditarCurso.Size = new Size(75, 23);
            btnEditarCurso.TabIndex = 6;
            btnEditarCurso.Text = "Editar";
            btnEditarCurso.UseVisualStyleBackColor = true;
            btnEditarCurso.Click += BtnEditarCurso_Click;
            // 
            // btnBuscarCurso
            // 
            btnBuscarCurso.Location = new Point(235, 14);
            btnBuscarCurso.Name = "btnBuscarCurso";
            btnBuscarCurso.Size = new Size(75, 23);
            btnBuscarCurso.TabIndex = 7;
            btnBuscarCurso.Text = "Buscar";
            btnBuscarCurso.UseVisualStyleBackColor = true;
            btnBuscarCurso.Click += BtnBuscarCurso_Click;
            // 
            // editarCurso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(319, 200);
            Controls.Add(btnBuscarCurso);
            Controls.Add(btnEditarCurso);
            Controls.Add(idMateriaInput);
            Controls.Add(descripcionInput);
            Controls.Add(idCursoInput);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "editarCurso";
            Text = "editarCurso";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox idCursoInput;
        private TextBox descripcionInput;
        private TextBox idMateriaInput;
        private Button btnEditarCurso;
        private Button btnBuscarCurso;
    }
}