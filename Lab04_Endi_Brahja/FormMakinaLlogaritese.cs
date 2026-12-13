using System.Globalization;

namespace Lab04_Endi_Brahja
{
    public partial class FormMakinaLlogaritese : Form
    {
        // no trailing zeros, no 1E-06
        private const string Formati = "0.############################";

        private readonly Llogaritesi llogaritesi = new Llogaritesi();
        private readonly string presja = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        private decimal numriIPare;
        private string? veprimi;
        private decimal memoria;
        private bool numerIRi = true;
        private bool sapoZgjodhVeprim;

        private record Llogaritja(string Teksti, decimal Rezultati)
        {
            public override string ToString() => Teksti;
        }

        public FormMakinaLlogaritese()
        {
            InitializeComponent();

            btnPresja.Text = presja;
            KeyPreview = true;

            foreach (Button b in new[] { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 })
                b.Click += Shifra_Click;
            foreach (Button b in new[] { btnShto, btnZbrit, btnShumezo, btnPjesto })
                b.Click += Veprimi_Click;

            btnPresja.Click += (s, e) => ShtoPresjen();
            btnBarazim.Click += (s, e) => Ekzekuto(Barazim);

            btnPerqindja.Click += (s, e) => Ekzekuto(() => VeprimMeNjeNumer("%", llogaritesi.Perqindja));
            btnRrenja.Click += (s, e) => Ekzekuto(() => VeprimMeNjeNumer("sqrt", llogaritesi.Rrenja));
            btnKatrori.Click += (s, e) => Ekzekuto(() => VeprimMeNjeNumer("sqr", llogaritesi.Katrori));
            btnInversi.Click += (s, e) => Ekzekuto(() => VeprimMeNjeNumer("1/", llogaritesi.Inversi));
            btnShenja.Click += (s, e) => NdryshoShenjen();

            btnC.Click += (s, e) => Pastro();
            btnCE.Click += (s, e) => PastroNumrin();
            btnFshi.Click += (s, e) => FshiShifren();

            btnMC.Click += (s, e) => memoria = 0;
            btnMR.Click += (s, e) => ShfaqNumrin(memoria);
            btnMPlus.Click += (s, e) => Ekzekuto(() => MemoriaShto(1));
            btnMMinus.Click += (s, e) => Ekzekuto(() => MemoriaShto(-1));

            lstHistoria.Click += lstHistoria_Click;
            KeyPress += FormMakinaLlogaritese_KeyPress;
        }

        private void Shifra_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
                ShtoShifren(btn.Text);
        }

        private void Veprimi_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
                Ekzekuto(() => ZgjidhVeprimin(btn.Text));
        }

        private void lstHistoria_Click(object? sender, EventArgs e)
        {
            if (lstHistoria.SelectedItem is Llogaritja llogaritja)
                ShfaqNumrin(llogaritja.Rezultati);
        }

        private void FormMakinaLlogaritese_KeyPress(object? sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsDigit(c))
                ShtoShifren(c.ToString());
            else if (c == '.' || c == ',')
                ShtoPresjen();
            else if ("+-*/".Contains(c))
                Ekzekuto(() => ZgjidhVeprimin(c.ToString()));
            else
                return;

            e.Handled = true;
        }

        // runs before the focused button gets Enter
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    Ekzekuto(Barazim);
                    return true;
                case Keys.Back:
                    FshiShifren();
                    return true;
                case Keys.Escape:
                    Pastro();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShtoShifren(string shifra)
        {
            if (numerIRi || lblEkrani.Text == "0")
            {
                lblEkrani.Text = shifra;
                numerIRi = false;
            }
            // decimal holds 28-29 digits
            else if (lblEkrani.Text.Length < 28)
            {
                lblEkrani.Text += shifra;
            }
            sapoZgjodhVeprim = false;
        }

        private void ShtoPresjen()
        {
            if (numerIRi)
            {
                lblEkrani.Text = "0";
                numerIRi = false;
            }
            if (!lblEkrani.Text.Contains(presja))
                lblEkrani.Text += presja;
            sapoZgjodhVeprim = false;
        }

        private void ZgjidhVeprimin(string v)
        {
            decimal numri = NumriAktual();

            // input order: 5 + 3 * 2 = 16
            if (veprimi != null && !sapoZgjodhVeprim)
                numri = llogaritesi.Llogarit(numriIPare, veprimi, numri);

            numriIPare = numri;
            veprimi = v;
            sapoZgjodhVeprim = true;
            numerIRi = true;
            lblEkrani.Text = Formato(numri);
            lblShprehja.Text = $"{Formato(numri)} {v}";
        }

        private void Barazim()
        {
            if (veprimi == null)
                return;

            decimal numri = NumriAktual();
            decimal rezultati = llogaritesi.Llogarit(numriIPare, veprimi, numri);
            string shprehja = $"{Formato(numriIPare)} {veprimi} {Formato(numri)} =";

            lstHistoria.Items.Add(new Llogaritja($"{shprehja} {Formato(rezultati)}", rezultati));
            lblShprehja.Text = shprehja;
            veprimi = null;
            ShfaqNumrin(rezultati);
        }

        private void VeprimMeNjeNumer(string emri, Func<decimal, decimal> funksioni)
        {
            decimal numri = NumriAktual();
            decimal rezultati = funksioni(numri);
            string shprehja = $"{emri}({Formato(numri)}) =";

            lstHistoria.Items.Add(new Llogaritja($"{shprehja} {Formato(rezultati)}", rezultati));
            lblShprehja.Text = shprehja;
            ShfaqNumrin(rezultati);
        }

        private void NdryshoShenjen()
        {
            lblEkrani.Text = Formato(llogaritesi.NdryshoShenjen(NumriAktual()));
            sapoZgjodhVeprim = false;
        }

        private void MemoriaShto(int shenja)
        {
            decimal numri = NumriAktual();
            memoria = shenja > 0 ? llogaritesi.Shto(memoria, numri) : llogaritesi.Zbrit(memoria, numri);
            numerIRi = true;
        }

        private void Pastro()
        {
            numriIPare = 0;
            veprimi = null;
            sapoZgjodhVeprim = false;
            lblShprehja.Text = "";
            PastroNumrin();
        }

        private void PastroNumrin()
        {
            lblEkrani.Text = "0";
            numerIRi = true;
        }

        private void FshiShifren()
        {
            if (numerIRi)
                return;

            string teksti = lblEkrani.Text.Substring(0, lblEkrani.Text.Length - 1);
            lblEkrani.Text = teksti == "" || teksti == "-" ? "0" : teksti;
        }

        private void ShfaqNumrin(decimal numri)
        {
            lblEkrani.Text = Formato(numri);
            numerIRi = true;
            sapoZgjodhVeprim = false;
        }

        private decimal NumriAktual()
        {
            return decimal.TryParse(lblEkrani.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal numri) ? numri : 0;
        }

        private string Formato(decimal numri)
        {
            return numri.ToString(Formati, CultureInfo.CurrentCulture);
        }

        private void Ekzekuto(Action veprim)
        {
            try
            {
                veprim();
            }
            catch (DivideByZeroException ex)
            {
                ShfaqGabimin(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ShfaqGabimin(ex.Message);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte shume e madhe");
            }
        }

        private void ShfaqGabimin(string mesazhi)
        {
            MessageBox.Show(mesazhi, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Pastro();
        }
    }
}
