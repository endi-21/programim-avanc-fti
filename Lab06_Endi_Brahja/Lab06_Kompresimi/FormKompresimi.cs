using System.Diagnostics;

namespace Lab06_Kompresimi
{
    public partial class FormKompresimi : Form
    {
        private const int NumriSimulimeve = 10;
        private static readonly string SkedariCsv = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "rezultatet_lab06.csv");

        private List<string> skedaret = new List<string>();
        private long madhesiaGjithsej;
        private CancellationTokenSource? anulimi;

        public FormKompresimi()
        {
            InitializeComponent();

            btnZgjidhDosjen.Click += btnZgjidhDosjen_Click;
            btnKompreso.Click += btnKompreso_Click;
            btnDekompreso.Click += btnDekompreso_Click;
            btnSimulo.Click += btnSimulo_Click;
            btnAnulo.Click += btnAnulo_Click;
            rbParalele.CheckedChanged += rbParalele_CheckedChanged;

            nudThreadet.Maximum = Environment.ProcessorCount;
            nudThreadet.Value = Environment.ProcessorCount;
            VendosGjendjen(false);
        }

        private void btnZgjidhDosjen_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog dialogu = new FolderBrowserDialog();
            if (dialogu.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                skedaret = Directory.GetFiles(dialogu.SelectedPath).ToList();
                MbushListen(ListaBurimit());
                lblDosja.Text = dialogu.SelectedPath;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShfaqGabimin(ex);
            }
        }

        private async void btnKompreso_Click(object? sender, EventArgs e)
        {
            if (!KaSkedare())
                return;

            using SaveFileDialog dialogu = new SaveFileDialog { Filter = "Arkiv (*.arkiv)|*.arkiv", FileName = "arkivi.arkiv" };
            if (dialogu.ShowDialog() != DialogResult.OK)
                return;

            await EkzekutoAsync(async token =>
            {
                (Rezultati rezultati, TimeSpan koha) = await KompresoAsync(dialogu.FileName, token);
                ShfaqRezultatin("Kompresimi", rezultati, koha);
            });
        }

        private async void btnDekompreso_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialoguArkivi = new OpenFileDialog { Filter = "Arkiv (*.arkiv)|*.arkiv" };
            if (dialoguArkivi.ShowDialog() != DialogResult.OK)
                return;

            using FolderBrowserDialog dialoguDosja = new FolderBrowserDialog();
            if (dialoguDosja.ShowDialog() != DialogResult.OK)
                return;

            await EkzekutoAsync(async token =>
            {
                MbushListen(Kompresori.LexoPermbajtjen(dialoguArkivi.FileName));
                Stopwatch ora = Stopwatch.StartNew();
                Rezultati rezultati = await Kompresori.DekompresoAsync(dialoguArkivi.FileName, dialoguDosja.SelectedPath, NumriThreadeve(), new Progress<Progresi>(ShfaqProgresin), token);
                ShfaqRezultatin("Dekompresimi", rezultati, ora.Elapsed);
            });
        }

        private async void btnSimulo_Click(object? sender, EventArgs e)
        {
            if (!KaSkedare())
                return;

            int threadet = NumriThreadeve();
            string arkivi = Path.Combine(Path.GetTempPath(), "simulimi_lab06.arkiv");

            await EkzekutoAsync(async token =>
            {
                if (!File.Exists(SkedariCsv))
                    await File.WriteAllTextAsync(SkedariCsv, "Simulimi,Thread-e,Koha (ms),Para (bajte),Pas (bajte)\n", token);

                for (int nr = 1; nr <= NumriSimulimeve; nr++)
                {
                    lblRezultati.Text = $"Simulimi {nr}/{NumriSimulimeve} me {threadet} thread-e...";
                    (Rezultati rezultati, TimeSpan koha) = await KompresoAsync(arkivi, token);
                    File.Delete(arkivi);
                    await File.AppendAllTextAsync(SkedariCsv, $"{nr},{threadet},{(long)koha.TotalMilliseconds},{rezultati.Para},{rezultati.Pas}\n", token);
                }
                lblRezultati.Text = $"{NumriSimulimeve} simulime me {threadet} thread-e u ruajten ne {SkedariCsv}";
            });
        }

        private void btnAnulo_Click(object? sender, EventArgs e)
        {
            anulimi?.Cancel();
        }

        private void rbParalele_CheckedChanged(object? sender, EventArgs e)
        {
            nudThreadet.Enabled = rbParalele.Checked;
        }

        private async Task<(Rezultati, TimeSpan)> KompresoAsync(string arkivi, CancellationToken token)
        {
            MbushListen(ListaBurimit());
            Stopwatch ora = Stopwatch.StartNew();
            Rezultati rezultati = await Kompresori.KompresoAsync(skedaret, arkivi, NumriThreadeve(), new Progress<Progresi>(ShfaqProgresin), token);
            return (rezultati, ora.Elapsed);
        }

        private async Task EkzekutoAsync(Func<CancellationToken, Task> puna)
        {
            anulimi = new CancellationTokenSource();
            VendosGjendjen(true);
            try
            {
                await puna(anulimi.Token);
            }
            catch (OperationCanceledException)
            {
                lblRezultati.Text = "";
                MessageBox.Show("Procesi u anulua dhe skedaret e paplote u fshine.", "Kompresimi");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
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

        private bool KaSkedare()
        {
            if (skedaret.Count > 0)
                return true;

            MessageBox.Show("Zgjidhni fillimisht nje dosje me skedare.", "Kompresimi");
            return false;
        }

        private int NumriThreadeve()
        {
            return rbParalele.Checked ? (int)nudThreadet.Value : 1;
        }

        private List<Skedari> ListaBurimit()
        {
            return skedaret.Select(s => new Skedari(Path.GetFileName(s), new FileInfo(s).Length)).ToList();
        }

        private void MbushListen(List<Skedari> lista)
        {
            lvSkedaret.Items.Clear();
            foreach (Skedari skedari in lista)
                lvSkedaret.Items.Add(new ListViewItem(new[] { skedari.Emri, "Ne pritje", FormatoMadhesine(skedari.Madhesia), "", "" }));

            madhesiaGjithsej = lista.Sum(s => s.Madhesia);
            pbProgresi.Value = 0;
        }

        private void ShfaqProgresin(Progresi progresi)
        {
            ListViewItem rreshti = lvSkedaret.Items[progresi.Indeksi];
            rreshti.SubItems[1].Text = progresi.Statusi;
            if (progresi.Statusi == "Perfunduar")
            {
                rreshti.SubItems[3].Text = FormatoMadhesine(progresi.Pas);
                rreshti.SubItems[4].Text = FormatoRaportin(progresi.Para, progresi.Pas);
            }

            int perqindja = madhesiaGjithsej == 0 ? 100 : (int)(progresi.Perpunuar * 100 / madhesiaGjithsej);
            pbProgresi.Value = Math.Min(100, Math.Max(pbProgresi.Value, perqindja));
        }

        private void ShfaqRezultatin(string veprimi, Rezultati rezultati, TimeSpan koha)
        {
            lblRezultati.Text = $"{veprimi}: {(long)koha.TotalMilliseconds} ms, para {FormatoMadhesine(rezultati.Para)}, pas {FormatoMadhesine(rezultati.Pas)}, raporti {FormatoRaportin(rezultati.Para, rezultati.Pas)}";
        }

        private void ShfaqGabimin(Exception ex)
        {
            string mesazhi = ex is InvalidDataException or EndOfStreamException
                ? "Arkivi eshte i demtuar ose nuk eshte krijuar nga ky program."
                : ex.Message;
            MessageBox.Show(mesazhi, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void VendosGjendjen(bool punon)
        {
            btnZgjidhDosjen.Enabled = !punon;
            btnKompreso.Enabled = !punon;
            btnDekompreso.Enabled = !punon;
            btnSimulo.Enabled = !punon;
            rbSekuenciale.Enabled = !punon;
            rbParalele.Enabled = !punon;
            nudThreadet.Enabled = !punon && rbParalele.Checked;
            btnAnulo.Enabled = punon;
        }

        private static string FormatoMadhesine(long bajte)
        {
            const double MB = 1024 * 1024;
            const double GB = MB * 1024;
            if (bajte < MB)
                return $"{bajte / 1024.0:0.0} KB";
            return bajte < GB ? $"{bajte / MB:0.00} MB" : $"{bajte / GB:0.00} GB";
        }

        private static string FormatoRaportin(long para, long pas)
        {
            return para == 0 ? "-" : $"{pas * 100.0 / para:0.0} %";
        }
    }
}
