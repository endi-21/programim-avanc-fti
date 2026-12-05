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
            txtEmri = new TextBox();
            labelEmri = new Label();
            labelMbiemri = new Label();
            txtMbiemri = new TextBox();
            labelMosha = new Label();
            txtMosha = new TextBox();
            SuspendLayout();
            // 
            // txtEmri
            // 
            txtEmri.Location = new Point(145, 12);
            txtEmri.Name = "txtEmri";
            txtEmri.Size = new Size(100, 23);
            txtEmri.TabIndex = 0;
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
            // 
            // labelMosha
            // 
            labelMosha.AutoSize = true;
            labelMosha.Location = new Point(93, 78);
            labelMosha.Name = "labelMosha";
            labelMosha.Size = new Size(43, 15);
            labelMosha.TabIndex = 5;
            labelMosha.Text = "Mosha";
            // 
            // txtMosha
            // 
            txtMosha.Location = new Point(145, 70);
            txtMosha.Name = "txtMosha";
            txtMosha.Size = new Size(100, 23);
            txtMosha.TabIndex = 4;
            // 
            // FormRegjistrimi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelMosha);
            Controls.Add(txtMosha);
            Controls.Add(labelMbiemri);
            Controls.Add(txtMbiemri);
            Controls.Add(labelEmri);
            Controls.Add(txtEmri);
            Name = "FormRegjistrimi";
            Text = "FormRegjistrimi";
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
    }
}
