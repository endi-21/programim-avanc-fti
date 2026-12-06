using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Lab02_Endi_Brahja
{
    public partial class FormRegjistrimi : Form
    {
        public FormRegjistrimi()
        {
            InitializeComponent();
        }



        private void Fusha_Changed(object sender, EventArgs e)
        {
            if (sender == chkKushtet)
                btnRegjistro.Enabled = chkKushtet.Checked;

            PerditesoProgresin();
        }

        private void PerditesoProgresin()
        {
            int plotesuar = 0;

            if (!string.IsNullOrWhiteSpace(txtEmri.Text)) plotesuar++;
            if (!string.IsNullOrWhiteSpace(txtMbiemri.Text)) plotesuar++;
            if (!string.IsNullOrWhiteSpace(txtEmail.Text)) plotesuar++;
            if (!string.IsNullOrWhiteSpace(txtMosha.Text)) plotesuar++;

            if (rbBachelor.Checked || rbMaster.Checked || rbDoktorature.Checked) plotesuar++;

            int interesa = 0;
            if (chkWeb.Checked) interesa++;
            if (chkDesktop.Checked) interesa++;
            if (chkDatabaza.Checked) interesa++;
            if (interesa >= 2) plotesuar++;

            if (chkKushtet.Checked) plotesuar++;

            int perqindja = plotesuar * 100 / 7;
            pbProgresi.Value = perqindja;
            labelProgresi.Text = $"Plotesuar {perqindja}%";

            if (perqindja < 50) labelProgresi.ForeColor = Color.Red;
            else if (perqindja < 100) labelProgresi.ForeColor = Color.Orange;
            else labelProgresi.ForeColor = Color.Green;
        }

        private void VetemShkronja_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void VetemNumra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void FushaDetyrueshme_Validating(object sender, CancelEventArgs e)
        {
            var txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                errorProvider.SetError(txt, "Fusha eshte e detyrueshme");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txt, "");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider.SetError(txtEmail, "Email nuk është i vlefshem");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtEmail, "");
            }
        }

        private void txtMosha_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(txtMosha.Text.Trim(), out int mosha))
            {
                errorProvider.SetError(txtMosha, "Shkruani moshen me numra");
                e.Cancel = true;
                return;
            }

            if (mosha < 16 || mosha > 100)
            {
                errorProvider.SetError(txtMosha, "Mosha duhet te jete nga 16 deri ne 100");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txtMosha, string.Empty);
        }
    }
}
