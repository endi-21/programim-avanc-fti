namespace Lab05_Server
{
    partial class FormServer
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
            lblSkedaret = new Label();
            lstSkedaret = new ListBox();
            lblPorti = new Label();
            nudPorti = new NumericUpDown();
            btnNis = new Button();
            btnNdalo = new Button();
            lblLog = new Label();
            lstLog = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudPorti).BeginInit();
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
            // lblSkedaret
            // 
            lblSkedaret.AutoSize = true;
            lblSkedaret.Location = new Point(12, 45);
            lblSkedaret.Name = "lblSkedaret";
            lblSkedaret.Size = new Size(56, 15);
            lblSkedaret.TabIndex = 2;
            lblSkedaret.Text = "Skedaret:";
            // 
            // lstSkedaret
            // 
            lstSkedaret.FormattingEnabled = true;
            lstSkedaret.Location = new Point(12, 63);
            lstSkedaret.Name = "lstSkedaret";
            lstSkedaret.Size = new Size(560, 154);
            lstSkedaret.TabIndex = 3;
            // 
            // lblPorti
            // 
            lblPorti.AutoSize = true;
            lblPorti.Location = new Point(12, 230);
            lblPorti.Name = "lblPorti";
            lblPorti.Size = new Size(38, 15);
            lblPorti.TabIndex = 4;
            lblPorti.Text = "Porti:";
            // 
            // nudPorti
            // 
            nudPorti.Location = new Point(56, 226);
            nudPorti.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudPorti.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPorti.Name = "nudPorti";
            nudPorti.Size = new Size(80, 23);
            nudPorti.TabIndex = 5;
            nudPorti.Value = new decimal(new int[] { 9000, 0, 0, 0 });
            // 
            // btnNis
            // 
            btnNis.Location = new Point(150, 226);
            btnNis.Name = "btnNis";
            btnNis.Size = new Size(110, 23);
            btnNis.TabIndex = 6;
            btnNis.Text = "Nis serverin";
            btnNis.UseVisualStyleBackColor = true;
            // 
            // btnNdalo
            // 
            btnNdalo.Location = new Point(266, 226);
            btnNdalo.Name = "btnNdalo";
            btnNdalo.Size = new Size(110, 23);
            btnNdalo.TabIndex = 7;
            btnNdalo.Text = "Ndalo serverin";
            btnNdalo.UseVisualStyleBackColor = true;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Location = new Point(12, 262);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(30, 15);
            lblLog.TabIndex = 8;
            lblLog.Text = "Log:";
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(12, 280);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(560, 184);
            lstLog.TabIndex = 9;
            // 
            // FormServer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 480);
            Controls.Add(lstLog);
            Controls.Add(lblLog);
            Controls.Add(btnNdalo);
            Controls.Add(btnNis);
            Controls.Add(nudPorti);
            Controls.Add(lblPorti);
            Controls.Add(lstSkedaret);
            Controls.Add(lblSkedaret);
            Controls.Add(lblDosja);
            Controls.Add(btnZgjidhDosjen);
            Name = "FormServer";
            Text = "Serveri";
            ((System.ComponentModel.ISupportInitialize)nudPorti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnZgjidhDosjen;
        private Label lblDosja;
        private Label lblSkedaret;
        private ListBox lstSkedaret;
        private Label lblPorti;
        private NumericUpDown nudPorti;
        private Button btnNis;
        private Button btnNdalo;
        private Label lblLog;
        private ListBox lstLog;
    }
}
