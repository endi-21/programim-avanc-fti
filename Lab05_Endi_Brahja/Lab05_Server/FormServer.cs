using System.Net.Sockets;

namespace Lab05_Server
{
    public partial class FormServer : Form
    {
        private string? dosja;
        private Serveri? serveri;

        public FormServer()
        {
            InitializeComponent();

            btnZgjidhDosjen.Click += btnZgjidhDosjen_Click;
            btnNis.Click += btnNis_Click;
            btnNdalo.Click += btnNdalo_Click;
            FormClosing += FormServer_FormClosing;

            VendosGjendjen(false);
        }

        private void btnZgjidhDosjen_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog dialogu = new FolderBrowserDialog();
            if (dialogu.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                FileInfo[] skedaret = new DirectoryInfo(dialogu.SelectedPath).GetFiles();
                lstSkedaret.Items.Clear();
                foreach (FileInfo skedari in skedaret)
                    lstSkedaret.Items.Add($"{skedari.Name} ({FormatoMadhesine(skedari.Length)})");

                dosja = dialogu.SelectedPath;
                lblDosja.Text = dosja;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosja nuk mund te lexohet: {ex.Message}", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNis_Click(object? sender, EventArgs e)
        {
            if (dosja == null)
            {
                MessageBox.Show("Zgjidhni fillimisht dosjen qe do te ndahet.", "Serveri");
                return;
            }

            try
            {
                Serveri serveriIRi = new Serveri(dosja, Log);
                serveriIRi.Nis((int)nudPorti.Value);
                serveri = serveriIRi;
                VendosGjendjen(true);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Serveri nuk mund te niset: {ex.Message}", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNdalo_Click(object? sender, EventArgs e)
        {
            serveri?.Ndalo();
            serveri = null;
            VendosGjendjen(false);
        }

        private void FormServer_FormClosing(object? sender, FormClosingEventArgs e)
        {
            serveri?.Ndalo();
        }

        private void VendosGjendjen(bool punon)
        {
            btnNis.Enabled = !punon;
            btnNdalo.Enabled = punon;
            btnZgjidhDosjen.Enabled = !punon;
            nudPorti.Enabled = !punon;
        }

        private void Log(string mesazhi)
        {
            if (IsDisposed)
                return;

            string rreshti = $"[{DateTime.Now:HH:mm:ss}] {mesazhi}";
            if (InvokeRequired)
                BeginInvoke(() => lstLog.Items.Add(rreshti));
            else
                lstLog.Items.Add(rreshti);
        }

        private static string FormatoMadhesine(long bajte)
        {
            const double MB = 1024 * 1024;
            return bajte < MB ? $"{bajte / 1024.0:0.0} KB" : $"{bajte / MB:0.00} MB";
        }
    }
}
