namespace Punto
{
    partial class frmLogin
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
            btnLogin_Click = new Button();
            Usuario = new Label();
            txtUser = new TextBox();
            txtPassword = new TextBox();
            Password = new Label();
            SuspendLayout();
            // 
            // btnLogin_Click
            // 
            btnLogin_Click.BackColor = SystemColors.Highlight;
            btnLogin_Click.ForeColor = SystemColors.ButtonHighlight;
            btnLogin_Click.Location = new Point(318, 321);
            btnLogin_Click.Name = "btnLogin_Click";
            btnLogin_Click.Size = new Size(112, 34);
            btnLogin_Click.TabIndex = 0;
            btnLogin_Click.Text = "Ingresar";
            btnLogin_Click.UseVisualStyleBackColor = false;
            btnLogin_Click.Click += btnLogin_Click_Click;
            // 
            // Usuario
            // 
            Usuario.AutoSize = true;
            Usuario.BackColor = SystemColors.ActiveCaption;
            Usuario.Location = new Point(105, 57);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(166, 25);
            Usuario.TabIndex = 1;
            Usuario.Text = "Nombre de usuario";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(105, 119);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(150, 31);
            txtUser.TabIndex = 2;
            txtUser.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(105, 216);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 3;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.BackColor = SystemColors.GradientActiveCaption;
            Password.Location = new Point(105, 173);
            Password.Name = "Password";
            Password.Size = new Size(87, 25);
            Password.TabIndex = 4;
            Password.Text = "Password";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(Password);
            Controls.Add(txtPassword);
            Controls.Add(txtUser);
            Controls.Add(Usuario);
            Controls.Add(btnLogin_Click);
            Name = "frmLogin";
            Text = "Form1";
            Load += frmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin_Click;
        private Label Usuario;
        private TextBox txtUser;
        private TextBox txtPassword;
        private Label Password;
    }
}
