namespace Lab06_Kompresimi
{
    partial class FormKompresimi
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnZgjidhDosjen = new Button();
            lblDosja = new Label();
            lvSkedaret = new ListView();
            colEmri = new ColumnHeader();
            colStatusi = new ColumnHeader();
            colPara = new ColumnHeader();
            colPas = new ColumnHeader();
            colRaporti = new ColumnHeader();
            rbSekuenciale = new RadioButton();
            rbParalele = new RadioButton();
            lblThreadet = new Label();
            nudThreadet = new NumericUpDown();
            btnKompreso = new Button();
            btnDekompreso = new Button();
            btnSimulo = new Button();
            btnAnulo = new Button();
            pbProgresi = new ProgressBar();
            lblRezultati = new Label();
            ((System.ComponentModel.ISupportInitialize)nudThreadet).BeginInit();
            SuspendLayout();
            //
            // btnZgjidhDosjen
            //
            btnZgjidhDosjen.Location = new Point(12, 12);
            btnZgjidhDosjen.Name = "btnZgjidhDosjen";
            btnZgjidhDosjen.Size = new Size(110, 23);
            btnZgjidhDosjen.TabIndex = 0;
            btnZgjidhDosjen.Text = "Zgjidh dosjen";
            btnZgjidhDosjen.UseVisualStyleBackColor = true;
            //
            // lblDosja
            //
            lblDosja.AutoSize = true;
            lblDosja.Location = new Point(128, 16);
            lblDosja.Name = "lblDosja";
            lblDosja.Size = new Size(135, 15);
            lblDosja.TabIndex = 1;
            lblDosja.Text = "Asnje dosje e zgjedhur";
            //
            // lvSkedaret
            //
            lvSkedaret.Columns.AddRange(new ColumnHeader[] { colEmri, colStatusi, colPara, colPas, colRaporti });
            lvSkedaret.FullRowSelect = true;
            lvSkedaret.Location = new Point(12, 45);
            lvSkedaret.Name = "lvSkedaret";
            lvSkedaret.Size = new Size(660, 260);
            lvSkedaret.TabIndex = 2;
            lvSkedaret.UseCompatibleStateImageBehavior = false;
            lvSkedaret.View = View.Details;
            //
            // colEmri
            //
            colEmri.Text = "Emri";
            colEmri.Width = 230;
            //
            // colStatusi
            //
            colStatusi.Text = "Statusi";
            colStatusi.Width = 100;
            //
            // colPara
            //
            colPara.Text = "Para";
            colPara.Width = 100;
            //
            // colPas
            //
            colPas.Text = "Pas";
            colPas.Width = 100;
            //
            // colRaporti
            //
            colRaporti.Text = "Raporti";
            colRaporti.Width = 80;
            //
            // rbSekuenciale
            //
            rbSekuenciale.AutoSize = true;
            rbSekuenciale.Checked = true;
            rbSekuenciale.Location = new Point(12, 318);
            rbSekuenciale.Name = "rbSekuenciale";
            rbSekuenciale.Size = new Size(147, 19);
            rbSekuenciale.TabIndex = 3;
            rbSekuenciale.TabStop = true;
            rbSekuenciale.Text = "Sekuenciale (1 thread)";
            rbSekuenciale.UseVisualStyleBackColor = true;
            //
            // rbParalele
            //
            rbParalele.AutoSize = true;
            rbParalele.Location = new Point(175, 318);
            rbParalele.Name = "rbParalele";
            rbParalele.Size = new Size(67, 19);
            rbParalele.TabIndex = 4;
            rbParalele.Text = "Paralele";
            rbParalele.UseVisualStyleBackColor = true;
            //
            // lblThreadet
            //
            lblThreadet.AutoSize = true;
            lblThreadet.Location = new Point(260, 320);
            lblThreadet.Name = "lblThreadet";
            lblThreadet.Size = new Size(55, 15);
            lblThreadet.TabIndex = 5;
            lblThreadet.Text = "Thread-e:";
            //
            // nudThreadet
            //
            nudThreadet.Location = new Point(321, 316);
            nudThreadet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudThreadet.Name = "nudThreadet";
            nudThreadet.Size = new Size(60, 23);
            nudThreadet.TabIndex = 6;
            nudThreadet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnKompreso
            //
            btnKompreso.Location = new Point(12, 352);
            btnKompreso.Name = "btnKompreso";
            btnKompreso.Size = new Size(100, 23);
            btnKompreso.TabIndex = 7;
            btnKompreso.Text = "Kompreso";
            btnKompreso.UseVisualStyleBackColor = true;
            //
            // btnDekompreso
            //
            btnDekompreso.Location = new Point(118, 352);
            btnDekompreso.Name = "btnDekompreso";
            btnDekompreso.Size = new Size(100, 23);
            btnDekompreso.TabIndex = 8;
            btnDekompreso.Text = "Dekompreso";
            btnDekompreso.UseVisualStyleBackColor = true;
            //
            // btnSimulo
            //
            btnSimulo.Location = new Point(224, 352);
            btnSimulo.Name = "btnSimulo";
            btnSimulo.Size = new Size(110, 23);
            btnSimulo.TabIndex = 9;
            btnSimulo.Text = "Simulo 10 here";
            btnSimulo.UseVisualStyleBackColor = true;
            //
            // btnAnulo
            //
            btnAnulo.Location = new Point(340, 352);
            btnAnulo.Name = "btnAnulo";
            btnAnulo.Size = new Size(75, 23);
            btnAnulo.TabIndex = 10;
            btnAnulo.Text = "Anulo";
            btnAnulo.UseVisualStyleBackColor = true;
            //
            // pbProgresi
            //
            pbProgresi.Location = new Point(12, 388);
            pbProgresi.Name = "pbProgresi";
            pbProgresi.Size = new Size(660, 23);
            pbProgresi.TabIndex = 11;
            //
            // lblRezultati
            //
            lblRezultati.AutoSize = true;
            lblRezultati.Location = new Point(12, 422);
            lblRezultati.Name = "lblRezultati";
            lblRezultati.Size = new Size(0, 15);
            lblRezultati.TabIndex = 12;
            //
            // FormKompresimi
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 451);
            Controls.Add(lblRezultati);
            Controls.Add(pbProgresi);
            Controls.Add(btnAnulo);
            Controls.Add(btnSimulo);
            Controls.Add(btnDekompreso);
            Controls.Add(btnKompreso);
            Controls.Add(nudThreadet);
            Controls.Add(lblThreadet);
            Controls.Add(rbParalele);
            Controls.Add(rbSekuenciale);
            Controls.Add(lvSkedaret);
            Controls.Add(lblDosja);
            Controls.Add(btnZgjidhDosjen);
            Name = "FormKompresimi";
            Text = "Kompresimi";
            ((System.ComponentModel.ISupportInitialize)nudThreadet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnZgjidhDosjen;
        private Label lblDosja;
        private ListView lvSkedaret;
        private ColumnHeader colEmri;
        private ColumnHeader colStatusi;
        private ColumnHeader colPara;
        private ColumnHeader colPas;
        private ColumnHeader colRaporti;
        private RadioButton rbSekuenciale;
        private RadioButton rbParalele;
        private Label lblThreadet;
        private NumericUpDown nudThreadet;
        private Button btnKompreso;
        private Button btnDekompreso;
        private Button btnSimulo;
        private Button btnAnulo;
        private ProgressBar pbProgresi;
        private Label lblRezultati;
    }
}
