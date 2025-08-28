namespace winFormsSchedule.View
{
    partial class UscAddCommitment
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
            dtpHour = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            dtpDate = new DateTimePicker();
            txbDescription = new TextBox();
            label2 = new Label();
            txbTitle = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dtpHour);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dtpDate);
            panel1.Controls.Add(txbDescription);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txbTitle);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(704, 487);
            panel1.TabIndex = 0;
            // 
            // dtpHour
            // 
            dtpHour.Anchor = AnchorStyles.Top;
            dtpHour.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHour.Format = DateTimePickerFormat.Time;
            dtpHour.Location = new Point(352, 424);
            dtpHour.Name = "dtpHour";
            dtpHour.ShowUpDown = true;
            dtpHour.Size = new Size(227, 33);
            dtpHour.TabIndex = 7;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(352, 396);
            label4.Name = "label4";
            label4.Size = new Size(57, 25);
            label4.TabIndex = 6;
            label4.Text = "Hora:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(119, 396);
            label3.Name = "label3";
            label3.Size = new Size(55, 25);
            label3.TabIndex = 5;
            label3.Text = "Data:";
            // 
            // dtpDate
            // 
            dtpDate.Anchor = AnchorStyles.Top;
            dtpDate.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(119, 424);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(227, 33);
            dtpDate.TabIndex = 4;
            // 
            // txbDescription
            // 
            txbDescription.Anchor = AnchorStyles.Top;
            txbDescription.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbDescription.Location = new Point(118, 180);
            txbDescription.Multiline = true;
            txbDescription.Name = "txbDescription";
            txbDescription.Size = new Size(461, 197);
            txbDescription.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(118, 152);
            label2.Name = "label2";
            label2.Size = new Size(98, 25);
            label2.TabIndex = 2;
            label2.Text = "Descrição:";
            // 
            // txbTitle
            // 
            txbTitle.Anchor = AnchorStyles.Top;
            txbTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbTitle.Location = new Point(118, 107);
            txbTitle.Name = "txbTitle";
            txbTitle.Size = new Size(461, 33);
            txbTitle.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(118, 79);
            label1.Name = "label1";
            label1.Size = new Size(212, 25);
            label1.TabIndex = 0;
            label1.Text = "Título do Compromisso:";
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top;
            btnClear.Location = new Point(271, 502);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 1;
            btnClear.Text = "Limpar";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top;
            btnSave.Location = new Point(352, 502);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Salvar";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // UscAddCommitment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(panel1);
            Name = "UscAddCommitment";
            Size = new Size(704, 568);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private DateTimePicker dtpDate;
        private TextBox txbDescription;
        private Label label2;
        private TextBox txbTitle;
        private Label label1;
        private Button btnClear;
        private Button btnSave;
        private DateTimePicker dtpHour;
        private Label label4;
    }
}
