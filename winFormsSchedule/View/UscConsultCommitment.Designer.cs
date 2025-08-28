namespace winFormsSchedule.View
{
    partial class UscConsultCommitment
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
            tlpPanel = new TableLayoutPanel();
            SuspendLayout();
            // 
            // tlpPanel
            // 
            tlpPanel.AutoScroll = true;
            tlpPanel.AutoSize = true;
            tlpPanel.ColumnCount = 1;
            tlpPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPanel.Dock = DockStyle.Fill;
            tlpPanel.Location = new Point(0, 0);
            tlpPanel.Name = "tlpPanel";
            tlpPanel.RowCount = 1;
            tlpPanel.RowStyles.Add(new RowStyle());
            tlpPanel.Size = new Size(853, 628);
            tlpPanel.TabIndex = 0;
            // 
            // UscConsultCommitment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpPanel);
            Name = "UscConsultCommitment";
            Size = new Size(853, 628);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpPanel;
    }
}
