namespace dsHairSystem
{
    partial class LoginScreen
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
            panelLogin = new Panel();
            buttonLogin = new Button();
            senhaLogin = new TextBox();
            emailLogin = new TextBox();
            label1 = new Label();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.Anchor = AnchorStyles.None;
            panelLogin.BackColor = Color.White;
            panelLogin.Controls.Add(buttonLogin);
            panelLogin.Controls.Add(senhaLogin);
            panelLogin.Controls.Add(emailLogin);
            panelLogin.Controls.Add(label1);
            panelLogin.Location = new Point(383, 45);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(450, 450);
            panelLogin.TabIndex = 0;
            panelLogin.Paint += panelLogin_Paint;
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = SystemColors.Highlight;
            buttonLogin.FlatAppearance.BorderSize = 0;
            buttonLogin.FlatStyle = FlatStyle.Flat;
            buttonLogin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            buttonLogin.ForeColor = Color.White;
            buttonLogin.Location = new Point(173, 353);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(119, 37);
            buttonLogin.TabIndex = 3;
            buttonLogin.Text = "Entrar";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click_1;
            // 
            // senhaLogin
            // 
            senhaLogin.BorderStyle = BorderStyle.FixedSingle;
            senhaLogin.Font = new Font("Segoe UI", 13F);
            senhaLogin.Location = new Point(85, 266);
            senhaLogin.Name = "senhaLogin";
            senhaLogin.PlaceholderText = "Digite a senha";
            senhaLogin.Size = new Size(288, 31);
            senhaLogin.TabIndex = 2;
            senhaLogin.UseSystemPasswordChar = true;
            senhaLogin.KeyDown += senhaLogin_KeyDown;
            // 
            // emailLogin
            // 
            emailLogin.BorderStyle = BorderStyle.FixedSingle;
            emailLogin.Font = new Font("Segoe UI", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            emailLogin.Location = new Point(85, 171);
            emailLogin.Name = "emailLogin";
            emailLogin.PlaceholderText = "Digite o e-mail";
            emailLogin.Size = new Size(288, 30);
            emailLogin.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(45, 45, 48);
            label1.Location = new Point(136, 68);
            label1.Name = "label1";
            label1.Size = new Size(185, 32);
            label1.TabIndex = 1;
            label1.Text = "Ds Hair System";
            // 
            // LoginScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1231, 534);
            Controls.Add(panelLogin);
            Font = new Font("Microsoft Sans Serif", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ds Hair System";
            WindowState = FormWindowState.Maximized;
            Load += LoginScreen_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private Label label1;
        private TextBox emailLogin;
        private TextBox senhaLogin;
        private Button buttonLogin;
    }
}
