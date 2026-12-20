using System.Diagnostics;
using System.Net.Sockets;

namespace Lab05_Klient
{
    public partial class FormKlient : Form
    {
        private const int DiskuPlot = unchecked((int)0x80070070);
        private const int DiskuPlotHandle = unchecked((int)0x80070027);
        private const int SkedarIHapur = unchecked((int)0x80070020);

        private Klienti? klienti;
        private CancellationTokenSource? anulimi;

        public FormKlient()
        {
            InitializeComponent();

            btnLidhu.Click += btnLidhu_Click;
            btnShkarko.Click += btnShkarko_Click;
            btnAnulo.Click += btnAnulo_Click;

            btnShkarko.Enabled = false;
            btnAnulo.Enabled = false;
        }

        private async void btnLidhu_Click(object? sender, EventArgs e)
        {
            string hosti = txtIP.Text.Trim();
            if (hosti == "")
            {
                MessageBox.Show("Shkruani adresen IP te serverit.", "Klienti");
                return;
            }

            btnLidhu.Enabled = false;
            try
            {
                Klienti klientiIRi = new Klienti(hosti, (int)nudPorti.Value);
                List<Skedari> lista = await klientiIRi.MerrListenAsync();

                klienti = klientiIRi;
                lstSkedaret.Items.Clear();
                foreach (Skedari skedari in lista)
                    lstSkedaret.Items.Add(skedari);
                btnShkarko.Enabled = true;
            }
            catch (Exception ex) when (ex is SocketException or IOException)
            {
                ShfaqGabimin(ex);
            }
            finally
            {
                btnLidhu.Enabled = true;
            }
        }

        private async void btnShkarko_Click(object? sender, EventArgs e)
        {
            if (klienti == null || lstSkedaret.SelectedItem is not Skedari skedari)
            {
                MessageBox.Show("Zgjidhni nje skedar nga lista.", "Klienti");
                return;
            }

            using SaveFileDialog dialogu = new SaveFileDialog { FileName = skedari.Emri };
            if (dialogu.ShowDialog() != DialogResult.OK)
                return;

            anulimi = new CancellationTokenSource();
            VendosGjendjen(true);
            pbShkarkimi.Value = 0;
            Stopwatch ora = Stopwatch.StartNew();
            Progress<long> progresi = new Progress<long>(marre => ShfaqProgresin(marre, skedari.Madhesia, ora));

            try
            {
                long madhesia = await klienti.ShkarkoAsync(skedari.Emri, dialogu.FileName, progresi, anulimi.Token);
                ora.Stop();
                pbShkarkimi.Value = 100;
                MessageBox.Show($"Skedari: {skedari.Emri}\nMadhesia: {Skedari.FormatoMadhesine(madhesia)}\nKoha: {ora.Elapsed.TotalSeconds:0.00} s",
                    "Shkarkimi perfundoi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Shkarkimi u anulua dhe skedari i paplote u fshi.", "Klienti");
            }
            catch (Exception ex) when (ex is SocketException or IOException or UnauthorizedAccessException or GabimNgaServeri)
            {
                ShfaqGabimin(ex);
            }
            finally
            {
                anulimi.Dispose();
                anulimi = null;
                VendosGjendjen(false);
            }
        }

        private void btnAnulo_Click(object? sender, EventArgs e)
        {
            anulimi?.Cancel();
        }

        private void ShfaqProgresin(long marre, long gjithsej, Stopwatch ora)
        {
            pbShkarkimi.Value = gjithsej == 0 ? 100 : (int)Math.Min(100, marre * 100 / gjithsej);

            double sekonda = ora.Elapsed.TotalSeconds;
            if (sekonda > 0)
                lblShpejtesia.Text = $"{marre / 1024.0 / 1024.0 / sekonda:0.00} MB/s";
        }

        private void VendosGjendjen(bool shkarkon)
        {
            btnShkarko.Enabled = !shkarkon;
            btnLidhu.Enabled = !shkarkon;
            btnAnulo.Enabled = shkarkon;
        }

        private void ShfaqGabimin(Exception ex)
        {
            string mesazhi = ex switch
            {
                SocketException => "Serveri nuk eshte ndezur ose nuk arrihet.",
                GabimNgaServeri => $"Serveri u pergjigj: {ex.Message}",
                UnauthorizedAccessException => "Nuk ka leje per te shkruar ne kete vend.",
                IOException when ex.HResult is DiskuPlot or DiskuPlotHandle => "Disku eshte plot.",
                IOException when ex.HResult == SkedarIHapur => "Skedari ne destinacion eshte i hapur nga nje program tjeter.",
                _ => $"Lidhja me serverin u nderpre: {ex.Message}"
            };
            MessageBox.Show(mesazhi, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
