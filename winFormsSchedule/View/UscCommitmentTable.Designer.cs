namespace winFormsSchedule.View
{
    partial class UscCommitmentTable
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            lblTime = new Label();
            lblTitle = new Label();
            lblDescription = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTime);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblDescription);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(729, 150);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.BackColor = SystemColors.AppWorkspace;
            label1.Location = new Point(35, 129);
            label1.Name = "label1";
            label1.Size = new Size(664, 3);
            label1.TabIndex = 3;
            // 
            // lblTime
            // 
            lblTime.Anchor = AnchorStyles.Top;
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(64, 21);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(44, 21);
            lblTime.TabIndex = 2;
            lblTime.Text = "Time";
            lblTime.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(174, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(481, 21);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Title";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Top;
            lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(174, 56);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(481, 78);
            lblDescription.TabIndex = 0;
            lblDescription.Text = "Description";
            lblDescription.TextAlign = ContentAlignment.TopCenter;
            // 
            // UscCommitmentTable
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "UscCommitmentTable";
            Size = new Size(729, 150);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblDescription;
        private Label lblTime;
        private Label lblTitle;
        private Label label1;
    }
}
