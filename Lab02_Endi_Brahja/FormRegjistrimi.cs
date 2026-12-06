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
            labelProgresi.Text = $"Plotësuar {perqindja}%";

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
    }
}
