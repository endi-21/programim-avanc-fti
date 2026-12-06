namespace Lab02_Endi_Brahja
{
    partial class FormRegjistrimi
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
            components = new System.ComponentModel.Container();
            txtEmri = new TextBox();
            labelEmri = new Label();
            labelMbiemri = new Label();
            txtMbiemri = new TextBox();
            labelMosha = new Label();
            txtMosha = new TextBox();
            txtEmail = new TextBox();
            labelEmail = new Label();
            grpNiveli = new GroupBox();
            rbBachelor = new RadioButton();
            rbMaster = new RadioButton();
            rbDoktorature = new RadioButton();
            chkWeb = new CheckBox();
            labelInteresat = new Label();
            chkDesktop = new CheckBox();
            chkDatabaza = new CheckBox();
            labelKushtet = new Label();
            chkKushtet = new CheckBox();
            pbProgresi = new ProgressBar();
            labelProgresi = new Label();
            btnRegjistro = new Button();
            btnPastro = new Button();
            lstStudentet = new ListBox();
            errorProvider = new ErrorProvider(components);
            toolTip = new ToolTip(components);
            grpNiveli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // txtEmri
            // 
            txtEmri.Location = new Point(145, 12);
            txtEmri.Name = "txtEmri";
            txtEmri.Size = new Size(100, 23);
            txtEmri.TabIndex = 0;
            toolTip.SetToolTip(txtEmri, "Vetem shkronja");
            txtEmri.TextChanged += txtEmri_TextChanged;
            // 
            // labelEmri
            // 
            labelEmri.AutoSize = true;
            labelEmri.Location = new Point(93, 20);
            labelEmri.Name = "labelEmri";
            labelEmri.Size = new Size(31, 15);
            labelEmri.TabIndex = 1;
            labelEmri.Text = "Emri";
            // 
            // labelMbiemri
            // 
            labelMbiemri.AutoSize = true;
            labelMbiemri.Location = new Point(93, 49);
            labelMbiemri.Name = "labelMbiemri";
            labelMbiemri.Size = new Size(52, 15);
            labelMbiemri.TabIndex = 3;
            labelMbiemri.Text = "Mbiemri";
            // 
            // txtMbiemri
            // 
            txtMbiemri.Location = new Point(145, 41);
            txtMbiemri.Name = "txtMbiemri";
            txtMbiemri.Size = new Size(100, 23);
            txtMbiemri.TabIndex = 2;
            toolTip.SetToolTip(txtMbiemri, "Vetem shkronja");
            // 
            // labelMosha
            // 
            labelMosha.AutoSize = true;
            labelMosha.Location = new Point(93, 107);
            labelMosha.Name = "labelMosha";
            labelMosha.Size = new Size(43, 15);
            labelMosha.TabIndex = 5;
            labelMosha.Text = "Mosha";
            // 
            // txtMosha
            // 
            txtMosha.Location = new Point(145, 99);
            txtMosha.Name = "txtMosha";
            txtMosha.Size = new Size(100, 23);
            txtMosha.TabIndex = 4;
            toolTip.SetToolTip(txtMosha, "Numer");
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(145, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 6;
            toolTip.SetToolTip(txtEmail, "psh: emri.mbiemri@fti.edu.al");
            txtEmail.TextChanged += textBox1_TextChanged;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(93, 78);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(36, 15);
            labelEmail.TabIndex = 7;
            labelEmail.Text = "Email";
            // 
            // grpNiveli
            // 
            grpNiveli.Controls.Add(rbDoktorature);
            grpNiveli.Controls.Add(rbMaster);
            grpNiveli.Controls.Add(rbBachelor);
            grpNiveli.Location = new Point(74, 140);
            grpNiveli.Name = "grpNiveli";
            grpNiveli.Size = new Size(230, 84);
            grpNiveli.TabIndex = 8;
            grpNiveli.TabStop = false;
            grpNiveli.Text = "Niveli i studimeve";
            // 
            // rbBachelor
            // 
            rbBachelor.AutoSize = true;
            rbBachelor.Location = new Point(133, 12);
            rbBachelor.Name = "rbBachelor";
            rbBachelor.Size = new Size(71, 19);
            rbBachelor.TabIndex = 0;
            rbBachelor.TabStop = true;
            rbBachelor.Text = "Bachelor";
            rbBachelor.UseVisualStyleBackColor = true;
            // 
            // rbMaster
            // 
            rbMaster.AutoSize = true;
            rbMaster.Location = new Point(133, 37);
            rbMaster.Name = "rbMaster";
            rbMaster.Size = new Size(61, 19);
            rbMaster.TabIndex = 1;
            rbMaster.TabStop = true;
            rbMaster.Text = "Master";
            rbMaster.UseVisualStyleBackColor = true;
            // 
            // rbDoktorature
            // 
            rbDoktorature.AutoSize = true;
            rbDoktorature.Location = new Point(133, 62);
            rbDoktorature.Name = "rbDoktorature";
            rbDoktorature.Size = new Size(88, 19);
            rbDoktorature.TabIndex = 2;
            rbDoktorature.TabStop = true;
            rbDoktorature.Text = "Doktorature";
            rbDoktorature.UseVisualStyleBackColor = true;
            rbDoktorature.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // chkWeb
            // 
            chkWeb.AutoSize = true;
            chkWeb.Location = new Point(151, 249);
            chkWeb.Name = "chkWeb";
            chkWeb.Size = new Size(50, 19);
            chkWeb.TabIndex = 9;
            chkWeb.Text = "Web";
            chkWeb.UseVisualStyleBackColor = true;
            // 
            // labelInteresat
            // 
            labelInteresat.AutoSize = true;
            labelInteresat.Location = new Point(93, 249);
            labelInteresat.Name = "labelInteresat";
            labelInteresat.Size = new Size(52, 15);
            labelInteresat.TabIndex = 10;
            labelInteresat.Text = "Interesat";
            // 
            // chkDesktop
            // 
            chkDesktop.AutoSize = true;
            chkDesktop.Location = new Point(151, 274);
            chkDesktop.Name = "chkDesktop";
            chkDesktop.Size = new Size(69, 19);
            chkDesktop.TabIndex = 11;
            chkDesktop.Text = "Desktop";
            chkDesktop.UseVisualStyleBackColor = true;
            // 
            // chkDatabaza
            // 
            chkDatabaza.AutoSize = true;
            chkDatabaza.Location = new Point(151, 299);
            chkDatabaza.Name = "chkDatabaza";
            chkDatabaza.Size = new Size(74, 19);
            chkDatabaza.TabIndex = 12;
            chkDatabaza.Text = "Databaza";
            chkDatabaza.UseVisualStyleBackColor = true;
            // 
            // labelKushtet
            // 
            labelKushtet.AutoSize = true;
            labelKushtet.Location = new Point(62, 342);
            labelKushtet.Name = "labelKushtet";
            labelKushtet.Size = new Size(0, 15);
            labelKushtet.TabIndex = 13;
            // 
            // chkKushtet
            // 
            chkKushtet.AutoSize = true;
            chkKushtet.Location = new Point(122, 338);
            chkKushtet.Name = "chkKushtet";
            chkKushtet.Size = new Size(103, 19);
            chkKushtet.TabIndex = 14;
            chkKushtet.Text = "Pranoj Kushtet";
            chkKushtet.UseVisualStyleBackColor = true;
            // 
            // pbProgresi
            // 
            pbProgresi.Location = new Point(31, 412);
            pbProgresi.Name = "pbProgresi";
            pbProgresi.Size = new Size(509, 23);
            pbProgresi.TabIndex = 15;
            // 
            // labelProgresi
            // 
            labelProgresi.AutoSize = true;
            labelProgresi.Location = new Point(31, 438);
            labelProgresi.Name = "labelProgresi";
            labelProgresi.Size = new Size(78, 15);
            labelProgresi.TabIndex = 16;
            labelProgresi.Text = "Plotesuar: 0%";
            // 
            // btnRegjistro
            // 
            btnRegjistro.Enabled = false;
            btnRegjistro.Location = new Point(263, 342);
            btnRegjistro.Name = "btnRegjistro";
            btnRegjistro.Size = new Size(75, 23);
            btnRegjistro.TabIndex = 17;
            btnRegjistro.Text = "Regjistro";
            btnRegjistro.UseVisualStyleBackColor = true;
            // 
            // btnPastro
            // 
            btnPastro.Enabled = false;
            btnPastro.Location = new Point(344, 342);
            btnPastro.Name = "btnPastro";
            btnPastro.Size = new Size(75, 23);
            btnPastro.TabIndex = 18;
            btnPastro.Text = "Pastro";
            btnPastro.UseVisualStyleBackColor = true;
            // 
            // lstStudentet
            // 
            lstStudentet.FormattingEnabled = true;
            lstStudentet.Location = new Point(31, 471);
            lstStudentet.Name = "lstStudentet";
            lstStudentet.Size = new Size(120, 94);
            lstStudentet.TabIndex = 19;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FormRegjistrimi
            // 
            AcceptButton = btnRegjistro;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnPastro;
            ClientSize = new Size(584, 759);
            Controls.Add(lstStudentet);
            Controls.Add(btnPastro);
            Controls.Add(btnRegjistro);
            Controls.Add(labelProgresi);
            Controls.Add(pbProgresi);
            Controls.Add(chkKushtet);
            Controls.Add(labelKushtet);
            Controls.Add(chkDatabaza);
            Controls.Add(chkDesktop);
            Controls.Add(labelInteresat);
            Controls.Add(chkWeb);
            Controls.Add(grpNiveli);
            Controls.Add(labelEmail);
            Controls.Add(txtEmail);
            Controls.Add(labelMosha);
            Controls.Add(txtMosha);
            Controls.Add(labelMbiemri);
            Controls.Add(txtMbiemri);
            Controls.Add(labelEmri);
            Controls.Add(txtEmri);
            Name = "FormRegjistrimi";
            Text = "Regjistrimi i studentit";
            grpNiveli.ResumeLayout(false);
            grpNiveli.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmri;
        private Label labelEmri;
        private Label labelMbiemri;
        private TextBox txtMbiemri;
        private Label labelMosha;
        private TextBox txtMosha;
        private Label labelInteresat;
        private TextBox txtEmail;
        private Label labelEmail;
        private GroupBox grpNiveli;
        private RadioButton rbBachelor;
        private RadioButton rbDoktorature;
        private RadioButton rbMaster;
        private CheckBox chkWeb;
        private CheckBox chkDesktop;
        private CheckBox chkDatabaza;
        private Label labelKushtet;
        private CheckBox chkKushtet;
        private ProgressBar pbProgresi;
        private Label labelProgresi;
        private Button btnRegjistro;
        private Button btnPastro;
        private ListBox lstStudentet;
        private ErrorProvider errorProvider;
        private ToolTip toolTip;
    }
}
