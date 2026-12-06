namespace Lab03_CS
{
    public partial class FormLevizja : Form
    {
        private readonly Random rnd = new Random();

        public FormLevizja()
        {
            InitializeComponent();

            btnLevizX.Click += btnLevizX_Click;
            btnLevizY.Click += btnLevizY_Click;
            btnRivendos.Click += btnRivendos_Click;
            Load += FormLevizja_Load;
            Resize += FormLevizja_Resize;
        }

        private Point LlogaritPozicionin(int dx, int dy)
        {
            int x = lblFTI.Left + dx;
            int y = lblFTI.Top + dy;

            if (x + lblFTI.Width > ClientSize.Width) x = 0;
            if (y + lblFTI.Height > ClientSize.Height) y = 0;

            return new Point(x, y);
        }

        private void Leviz(int dx, int dy)
        {
            lblFTI.Location = LlogaritPozicionin(dx, dy);
            lblFTI.ForeColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            PerditesoStatusin();
        }

        private void QendroLabelin()
        {
            int x = (ClientSize.Width - lblFTI.Width) / 2;
            int y = (ClientSize.Height - lblFTI.Height) / 2;
            lblFTI.Location = new Point(x, y);
            PerditesoStatusin();
        }

        private void PerditesoStatusin()
        {
            Color c = lblFTI.ForeColor;
            lblStatusi.Text = $"X: {lblFTI.Left}, Y: {lblFTI.Top}, Ngjyra: #{c.R:X2}{c.G:X2}{c.B:X2}";
        }

        private void btnLevizX_Click(object? sender, EventArgs e)
        {
            Leviz((int)nudHapi.Value, 0);
        }

        private void btnLevizY_Click(object? sender, EventArgs e)
        {
            Leviz(0, (int)nudHapi.Value);
        }

        private void btnRivendos_Click(object? sender, EventArgs e)
        {
            QendroLabelin();
        }

        private void FormLevizja_Load(object? sender, EventArgs e)
        {
            QendroLabelin();
        }

        private void FormLevizja_Resize(object? sender, EventArgs e)
        {
            QendroLabelin();
        }
    }
}
