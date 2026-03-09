namespace dsHairSystem
{
    partial class ValorModal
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
            panel1 = new Panel();
            txtValor = new TextBox();
            label1 = new Label();
            btnConfirmarValor = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(txtValor);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnConfirmarValor);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // txtValor
            // 
            txtValor.Font = new Font("Segoe UI", 18F);
            txtValor.Location = new Point(211, 196);
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Valor do Serviço";
            txtValor.Size = new Size(364, 39);
            txtValor.TabIndex = 2;
            txtValor.TextChanged += txtValor_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(272, 132);
            label1.Name = "label1";
            label1.Size = new Size(225, 45);
            label1.TabIndex = 1;
            label1.Text = "Digite o valor";
            // 
            // btnConfirmarValor
            // 
            btnConfirmarValor.DialogResult = DialogResult.OK;
            btnConfirmarValor.Font = new Font("Segoe UI", 24F);
            btnConfirmarValor.Location = new Point(290, 256);
            btnConfirmarValor.Name = "btnConfirmarValor";
            btnConfirmarValor.Size = new Size(198, 53);
            btnConfirmarValor.TabIndex = 0;
            btnConfirmarValor.Text = "Confirmar";
            btnConfirmarValor.UseVisualStyleBackColor = true;
            btnConfirmarValor.Click += btnConfirmarValor_Click;
            // 
            // ValorModal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "ValorModal";
            Text = "ValorModal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnConfirmarValor;
        private Label label1;
        private TextBox txtValor;
    }
}