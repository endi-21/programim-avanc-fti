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
                errorProvider.SetError(txtEmail, "Email nuk eshte i vlefshem");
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
        private void PastroFormen()
        {
            txtEmri.Clear();
            txtMbiemri.Clear();
            txtEmail.Clear();
            txtMosha.Clear();

            rbBachelor.Checked = false;
            rbMaster.Checked = false;
            rbDoktorature.Checked = false;

            chkWeb.Checked = false;
            chkDesktop.Checked = false;
            chkDatabaza.Checked = false;
            chkKushtet.Checked = false;

            errorProvider.Clear();
            PerditesoProgresin();
        }

        private void btnRegjistro_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Korrigjoni fushat me gabime.", "Gabim");
                return;
            }

            if (pbProgresi.Value < 100)
            {
                MessageBox.Show("Plotesoni te gjitha fushat.", "Gabim");
                return;
            }

            int.TryParse(txtMosha.Text, out int mosha);

            var studenti = new Studenti
            {
                Emri = txtEmri.Text.Trim(),
                Mbiemri = txtMbiemri.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Mosha = mosha
            };

            if (rbBachelor.Checked) studenti.Niveli = "Bachelor";
            else if (rbMaster.Checked) studenti.Niveli = "Master";
            else studenti.Niveli = "Doktorature";

            if (chkWeb.Checked) studenti.Interesat.Add("Web");
            if (chkDesktop.Checked) studenti.Interesat.Add("Desktop");
            if (chkDatabaza.Checked) studenti.Interesat.Add("Databaza");

            lstStudentet.Items.Add(studenti);

            PastroFormen();
            labelProgresi.Text = "Plotesuar 0% - studenti u regjistrua";
        }

        private void btnPastro_Click(object sender, EventArgs e)
        {
            var pergjigja = MessageBox.Show(
            "A doni ta pastroni formen?",
            "Konfirmim",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (pergjigja == DialogResult.Yes)
                PastroFormen();
        }

        private void FormRegjistrimi_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (pbProgresi.Value == 0)
                return;

            var pergjigja = MessageBox.Show(
                "Keni te dhena te paruajtura. Doni ta mbyllni formen?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (pergjigja == DialogResult.No)
                e.Cancel = true;
        }

        private void FormRegjistrimi_Load(object sender, EventArgs e)
        {
            PerditesoProgresin();
        }
    }
}
