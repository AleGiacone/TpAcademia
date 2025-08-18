namespace WindowForms
{
    partial class editarUsuario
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
            label4 = new Label();
            label5 = new Label();
            idInput = new TextBox();
            buscarUsuario = new Button();
            nombreInput = new TextBox();
            apellidoInput = new TextBox();
            legajoInput = new TextBox();
            passwordInput = new TextBox();
            btnModificarUsuario = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "ID Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 39);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 68);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 2;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 97);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 3;
            label4.Text = "Legajo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 126);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 4;
            label5.Text = "Password";
            // 
            // idInput
            // 
            idInput.Location = new Point(94, 6);
            idInput.Name = "idInput";
            idInput.Size = new Size(100, 23);
            idInput.TabIndex = 5;
            // 
            // buscarUsuario
            // 
            buscarUsuario.Location = new Point(219, 5);
            buscarUsuario.Name = "buscarUsuario";
            buscarUsuario.Size = new Size(75, 23);
            buscarUsuario.TabIndex = 6;
            buscarUsuario.Text = "Buscar";
            buscarUsuario.UseVisualStyleBackColor = true;
            buscarUsuario.Click += BtnBuscarUsuario_Click;
            // 
            // nombreInput
            // 
            nombreInput.Location = new Point(94, 36);
            nombreInput.Name = "nombreInput";
            nombreInput.Size = new Size(100, 23);
            nombreInput.TabIndex = 7;
            // 
            // apellidoInput
            // 
            apellidoInput.Location = new Point(94, 65);
            apellidoInput.Name = "apellidoInput";
            apellidoInput.Size = new Size(100, 23);
            apellidoInput.TabIndex = 8;
            // 
            // legajoInput
            // 
            legajoInput.Location = new Point(94, 94);
            legajoInput.Name = "legajoInput";
            legajoInput.Size = new Size(100, 23);
            legajoInput.TabIndex = 9;
            // 
            // passwordInput
            // 
            passwordInput.Location = new Point(94, 123);
            passwordInput.Name = "passwordInput";
            passwordInput.Size = new Size(100, 23);
            passwordInput.TabIndex = 10;
            // 
            // btnModificarUsuario
            // 
            btnModificarUsuario.Location = new Point(219, 174);
            btnModificarUsuario.Name = "btnModificarUsuario";
            btnModificarUsuario.Size = new Size(75, 23);
            btnModificarUsuario.TabIndex = 11;
            btnModificarUsuario.Text = "Modificar";
            btnModificarUsuario.UseVisualStyleBackColor = true;
            btnModificarUsuario.Click += BtnModificarUsario_Click;
            // 
            // editarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 209);
            Controls.Add(btnModificarUsuario);
            Controls.Add(passwordInput);
            Controls.Add(legajoInput);
            Controls.Add(apellidoInput);
            Controls.Add(nombreInput);
            Controls.Add(buscarUsuario);
            Controls.Add(idInput);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "editarUsuario";
            Text = "editarUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox idInput;
        private Button buscarUsuario;
        private TextBox nombreInput;
        private TextBox apellidoInput;
        private TextBox legajoInput;
        private TextBox passwordInput;
        private Button btnModificarUsuario;
    }
}