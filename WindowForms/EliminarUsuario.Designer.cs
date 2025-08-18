namespace WindowForms
{
    partial class EliminarUsuario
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
            inputIdUsuario = new TextBox();
            btnEliminarUsuario = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "ID Usuario";
            // 
            // inputIdUsuario
            // 
            inputIdUsuario.Location = new Point(79, 26);
            inputIdUsuario.Name = "inputIdUsuario";
            inputIdUsuario.Size = new Size(100, 23);
            inputIdUsuario.TabIndex = 1;
            inputIdUsuario.TextChanged += textBox1_TextChanged;
            // 
            // btnEliminarUsuario
            // 
            btnEliminarUsuario.Location = new Point(215, 75);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(75, 23);
            btnEliminarUsuario.TabIndex = 2;
            btnEliminarUsuario.Text = "Eliminar";
            btnEliminarUsuario.UseVisualStyleBackColor = true;
            btnEliminarUsuario.Click += BtnEliminarUsuario_Click;
            // 
            // EliminarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(302, 110);
            Controls.Add(btnEliminarUsuario);
            Controls.Add(inputIdUsuario);
            Controls.Add(label1);
            Name = "EliminarUsuario";
            Text = "formEliminarUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox inputIdUsuario;
        private Button btnEliminarUsuario;
    }
}