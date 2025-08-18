namespace WindowForms
{
    partial class crearCurso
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
            descripcionInput = new TextBox();
            idCursoInput = new TextBox();
            btnCrearCurso = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Descripción";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 38);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 1;
            label2.Text = "ID de la materia";
            // 
            // descripcionInput
            // 
            descripcionInput.Location = new Point(122, 6);
            descripcionInput.Name = "descripcionInput";
            descripcionInput.Size = new Size(100, 23);
            descripcionInput.TabIndex = 2;
            // 
            // idCursoInput
            // 
            idCursoInput.Location = new Point(122, 35);
            idCursoInput.Name = "idCursoInput";
            idCursoInput.Size = new Size(100, 23);
            idCursoInput.TabIndex = 3;
            // 
            // btnCrearCurso
            // 
            btnCrearCurso.Location = new Point(217, 177);
            btnCrearCurso.Name = "btnCrearCurso";
            btnCrearCurso.Size = new Size(75, 23);
            btnCrearCurso.TabIndex = 4;
            btnCrearCurso.Text = "Crear";
            btnCrearCurso.UseVisualStyleBackColor = true;
            btnCrearCurso.Click += this.BtnCrearCurso_Click;
            // 
            // crearCurso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(304, 212);
            Controls.Add(btnCrearCurso);
            Controls.Add(idCursoInput);
            Controls.Add(descripcionInput);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "crearCurso";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox descripcionInput;
        private TextBox idCursoInput;
        private Button btnCrearCurso;
    }
}