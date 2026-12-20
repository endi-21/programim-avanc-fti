namespace Lab05_Klient
{
    partial class FormKlient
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
            lblIP = new Label();
            txtIP = new TextBox();
            lblPorti = new Label();
            nudPorti = new NumericUpDown();
            btnLidhu = new Button();
            lblSkedaret = new Label();
            lstSkedaret = new ListBox();
            btnShkarko = new Button();
            btnAnulo = new Button();
            pbShkarkimi = new ProgressBar();
            lblShpejtesia = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPorti).BeginInit();
            SuspendLayout();
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Location = new Point(12, 16);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(20, 15);
            lblIP.TabIndex = 0;
            lblIP.Text = "IP:";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(38, 12);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(150, 23);
            txtIP.TabIndex = 1;
            txtIP.Text = "127.0.0.1";
            // 
            // lblPorti
            // 
            lblPorti.AutoSize = true;
            lblPorti.Location = new Point(200, 16);
            lblPorti.Name = "lblPorti";
            lblPorti.Size = new Size(38, 15);
            lblPorti.TabIndex = 2;
            lblPorti.Text = "Porti:";
            // 
            // nudPorti
            // 
            nudPorti.Location = new Point(244, 12);
            nudPorti.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudPorti.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPorti.Name = "nudPorti";
            nudPorti.Size = new Size(80, 23);
            nudPorti.TabIndex = 3;
            nudPorti.Value = new decimal(new int[] { 9000, 0, 0, 0 });
            // 
            // btnLidhu
            // 
            btnLidhu.Location = new Point(336, 11);
            btnLidhu.Name = "btnLidhu";
            btnLidhu.Size = new Size(75, 23);
            btnLidhu.TabIndex = 4;
            btnLidhu.Text = "Lidhu";
            btnLidhu.UseVisualStyleBackColor = true;
            // 
            // lblSkedaret
            // 
            lblSkedaret.AutoSize = true;
            lblSkedaret.Location = new Point(12, 48);
            lblSkedaret.Name = "lblSkedaret";
            lblSkedaret.Size = new Size(109, 15);
            lblSkedaret.TabIndex = 5;
            lblSkedaret.Text = "Skedaret ne server:";
            // 
            // lstSkedaret
            // 
            lstSkedaret.FormattingEnabled = true;
            lstSkedaret.Location = new Point(12, 66);
            lstSkedaret.Name = "lstSkedaret";
            lstSkedaret.Size = new Size(460, 199);
            lstSkedaret.TabIndex = 6;
            // 
            // btnShkarko
            // 
            btnShkarko.Location = new Point(12, 276);
            btnShkarko.Name = "btnShkarko";
            btnShkarko.Size = new Size(90, 23);
            btnShkarko.TabIndex = 7;
            btnShkarko.Text = "Shkarko";
            btnShkarko.UseVisualStyleBackColor = true;
            // 
            // btnAnulo
            // 
            btnAnulo.Location = new Point(108, 276);
            btnAnulo.Name = "btnAnulo";
            btnAnulo.Size = new Size(75, 23);
            btnAnulo.TabIndex = 8;
            btnAnulo.Text = "Anulo";
            btnAnulo.UseVisualStyleBackColor = true;
            // 
            // pbShkarkimi
            // 
            pbShkarkimi.Location = new Point(12, 310);
            pbShkarkimi.Name = "pbShkarkimi";
            pbShkarkimi.Size = new Size(460, 23);
            pbShkarkimi.TabIndex = 9;
            // 
            // lblShpejtesia
            // 
            lblShpejtesia.AutoSize = true;
            lblShpejtesia.Location = new Point(12, 342);
            lblShpejtesia.Name = "lblShpejtesia";
            lblShpejtesia.Size = new Size(56, 15);
            lblShpejtesia.TabIndex = 10;
            lblShpejtesia.Text = "0.00 MB/s";
            // 
            // FormKlient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 370);
            Controls.Add(lblShpejtesia);
            Controls.Add(pbShkarkimi);
            Controls.Add(btnAnulo);
            Controls.Add(btnShkarko);
            Controls.Add(lstSkedaret);
            Controls.Add(lblSkedaret);
            Controls.Add(btnLidhu);
            Controls.Add(nudPorti);
            Controls.Add(lblPorti);
            Controls.Add(txtIP);
            Controls.Add(lblIP);
            Name = "FormKlient";
            Text = "Klienti";
            ((System.ComponentModel.ISupportInitialize)nudPorti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIP;
        private TextBox txtIP;
        private Label lblPorti;
        private NumericUpDown nudPorti;
        private Button btnLidhu;
        private Label lblSkedaret;
        private ListBox lstSkedaret;
        private Button btnShkarko;
        private Button btnAnulo;
        private ProgressBar pbShkarkimi;
        private Label lblShpejtesia;
    }
}
