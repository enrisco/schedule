namespace winFormsSchedule
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            panel1 = new Panel();
            lblConsultCommitment = new Label();
            lblAddCommitment = new Label();
            lblTitle = new Label();
            picIcon = new PictureBox();
            panel2 = new Panel();
            uscAddCommitment = new View.UscAddCommitment();
            uscConsultCommitment = new View.UscConsultCommitment();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.HotTrack;
            panel1.Controls.Add(lblConsultCommitment);
            panel1.Controls.Add(lblAddCommitment);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(picIcon);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(979, 77);
            panel1.TabIndex = 0;
            // 
            // lblConsultCommitment
            // 
            lblConsultCommitment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblConsultCommitment.AutoSize = true;
            lblConsultCommitment.Cursor = Cursors.Hand;
            lblConsultCommitment.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConsultCommitment.ForeColor = Color.White;
            lblConsultCommitment.Location = new Point(733, 22);
            lblConsultCommitment.Name = "lblConsultCommitment";
            lblConsultCommitment.Size = new Size(219, 32);
            lblConsultCommitment.TabIndex = 3;
            lblConsultCommitment.Text = "Consultar Agenda";
            // 
            // lblAddCommitment
            // 
            lblAddCommitment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblAddCommitment.AutoSize = true;
            lblAddCommitment.Cursor = Cursors.Hand;
            lblAddCommitment.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddCommitment.ForeColor = Color.Gold;
            lblAddCommitment.Location = new Point(455, 22);
            lblAddCommitment.Name = "lblAddCommitment";
            lblAddCommitment.Size = new Size(241, 32);
            lblAddCommitment.TabIndex = 2;
            lblAddCommitment.Text = "Novo Compromisso";
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(84, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(123, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Agenda";
            // 
            // picIcon
            // 
            picIcon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            picIcon.BackgroundImageLayout = ImageLayout.Stretch;
            picIcon.Image = (Image)resources.GetObject("picIcon.Image");
            picIcon.Location = new Point(12, 14);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(50, 50);
            picIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(uscAddCommitment);
            panel2.Controls.Add(uscConsultCommitment);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 77);
            panel2.Name = "panel2";
            panel2.Size = new Size(979, 602);
            panel2.TabIndex = 1;
            // 
            // uscAddCommitment
            // 
            uscAddCommitment.Dock = DockStyle.Fill;
            uscAddCommitment.Location = new Point(0, 0);
            uscAddCommitment.Name = "uscAddCommitment";
            uscAddCommitment.Size = new Size(979, 602);
            uscAddCommitment.TabIndex = 4;
            // 
            // uscConsultCommitment
            // 
            uscConsultCommitment.Dock = DockStyle.Fill;
            uscConsultCommitment.Location = new Point(0, 0);
            uscConsultCommitment.Name = "uscConsultCommitment";
            uscConsultCommitment.Size = new Size(979, 602);
            uscConsultCommitment.TabIndex = 0;
            uscConsultCommitment.Visible = false;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 679);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(995, 718);
            Name = "FrmMain";
            Text = "Agenda";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox picIcon;
        private Label lblTitle;
        private Label lblAddCommitment;
        private Label lblConsultCommitment;
        private Panel panel2;
        private View.UscAddCommitment uscAddCommitment;
        private View.UscConsultCommitment uscConsultCommitment;
    }
}
