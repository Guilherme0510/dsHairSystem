using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace dsHairSystem
{
    public partial class ValorModal : Form
    {

        public decimal ValorDigitado { get; private set; }
        public ValorModal()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnConfirmarValor_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtValor.Text, out decimal valor))
            {
                ValorDigitado = valor;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Digite um valor Válido");
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
