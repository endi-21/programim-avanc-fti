namespace Lab03_CS
{
    partial class FormLevizja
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
            lblStatusi = new Label();
            btnRivendos = new Button();
            nudHapi = new NumericUpDown();
            lblHapi = new Label();
            btnLevizY = new Button();
            btnLevizX = new Button();
            lblFTI = new Label();
            ((System.ComponentModel.ISupportInitialize)nudHapi).BeginInit();
            SuspendLayout();
            // 
            // lblStatusi
            // 
            lblStatusi.AutoSize = true;
            lblStatusi.Location = new Point(308, 295);
            lblStatusi.Name = "lblStatusi";
            lblStatusi.Size = new Size(141, 15);
            lblStatusi.TabIndex = 13;
            lblStatusi.Text = "X: 0, Y: 0, Ngjyra: #000000";
            // 
            // btnRivendos
            // 
            btnRivendos.Location = new Point(522, 241);
            btnRivendos.Name = "btnRivendos";
            btnRivendos.Size = new Size(75, 23);
            btnRivendos.TabIndex = 12;
            btnRivendos.Text = "Rivendos";
            btnRivendos.UseVisualStyleBackColor = true;
            // 
            // nudHapi
            // 
            nudHapi.Location = new Point(435, 241);
            nudHapi.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudHapi.Name = "nudHapi";
            nudHapi.Size = new Size(62, 23);
            nudHapi.TabIndex = 11;
            nudHapi.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblHapi
            // 
            lblHapi.AutoSize = true;
            lblHapi.Location = new Point(394, 245);
            lblHapi.Name = "lblHapi";
            lblHapi.Size = new Size(35, 15);
            lblHapi.TabIndex = 10;
            lblHapi.Text = "Hapi:";
            // 
            // btnLevizY
            // 
            btnLevizY.Location = new Point(298, 241);
            btnLevizY.Name = "btnLevizY";
            btnLevizY.Size = new Size(75, 23);
            btnLevizY.TabIndex = 9;
            btnLevizY.Text = "Leviz Y";
            btnLevizY.UseVisualStyleBackColor = true;
            // 
            // btnLevizX
            // 
            btnLevizX.Location = new Point(204, 241);
            btnLevizX.Name = "btnLevizX";
            btnLevizX.Size = new Size(75, 23);
            btnLevizX.TabIndex = 8;
            btnLevizX.Text = "Leviz X";
            btnLevizX.UseVisualStyleBackColor = true;
            // 
            // lblFTI
            // 
            lblFTI.AutoSize = true;
            lblFTI.Location = new Point(378, 141);
            lblFTI.Name = "lblFTI";
            lblFTI.Size = new Size(23, 15);
            lblFTI.TabIndex = 7;
            lblFTI.Text = "FTI";
            // 
            // FormLevizja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatusi);
            Controls.Add(btnRivendos);
            Controls.Add(nudHapi);
            Controls.Add(lblHapi);
            Controls.Add(btnLevizY);
            Controls.Add(btnLevizX);
            Controls.Add(lblFTI);
            Name = "FormLevizja";
            Text = "Levizja e Label-it";
            ((System.ComponentModel.ISupportInitialize)nudHapi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        internal Label lblStatusi;
        internal Button btnRivendos;
        internal NumericUpDown nudHapi;
        internal Label lblHapi;
        internal Button btnLevizY;
        internal Button btnLevizX;
        internal Label lblFTI;
    }
}
