namespace WindowForms
{
    partial class crearUsuario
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
            nombreInput = new TextBox();
            apellidoInput = new TextBox();
            legajoInput = new TextBox();
            passwordInput = new TextBox();
            btnAgregar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 51);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 83);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Legajo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 114);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 3;
            label4.Text = "Password";
            // 
            // nombreInput
            // 
            nombreInput.Location = new Point(91, 17);
            nombreInput.Name = "nombreInput";
            nombreInput.Size = new Size(100, 23);
            nombreInput.TabIndex = 4;
            // 
            // apellidoInput
            // 
            apellidoInput.Location = new Point(91, 48);
            apellidoInput.Name = "apellidoInput";
            apellidoInput.Size = new Size(100, 23);
            apellidoInput.TabIndex = 5;
            // 
            // legajoInput
            // 
            legajoInput.Location = new Point(91, 80);
            legajoInput.Name = "legajoInput";
            legajoInput.Size = new Size(100, 23);
            legajoInput.TabIndex = 6;
            // 
            // passwordInput
            // 
            passwordInput.Location = new Point(91, 109);
            passwordInput.Name = "passwordInput";
            passwordInput.Size = new Size(100, 23);
            passwordInput.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(202, 230);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += BtnCrearUsuario_Click;
            // 
            // crearUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 265);
            Controls.Add(btnAgregar);
            Controls.Add(passwordInput);
            Controls.Add(legajoInput);
            Controls.Add(apellidoInput);
            Controls.Add(nombreInput);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "crearUsuario";
            Text = "crearUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox nombreInput;
        private TextBox apellidoInput;
        private TextBox legajoInput;
        private TextBox passwordInput;
        private Button btnAgregar;
    }
}