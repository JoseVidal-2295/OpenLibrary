namespace OpenLibrary.WinForms.Forms
{
    partial class BookLookupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFile = new Label();
            txtFilePath = new TextBox();
            btnBrowse = new Button();
            dgvBooks = new DataGridView();
            lblStatus = new Label();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // lblFile
            // 
            lblFile.AutoSize = true;
            lblFile.Location = new Point(12, 16);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(55, 15);
            lblFile.TabIndex = 0;
            lblFile.Text = "ISBN file:";
            // 
            // txtFilePath
            // 
            txtFilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilePath.Location = new Point(80, 12);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(684, 23);
            txtFilePath.TabIndex = 1;
            txtFilePath.TabStop = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Location = new Point(770, 11);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(110, 25);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "&Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(12, 48);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(868, 430);
            dgvBooks.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.Location = new Point(12, 492);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(720, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Select a text file containing ISBNs separated by commas or line breaks.";
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExport.Enabled = false;
            btnExport.Location = new Point(750, 487);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 28);
            btnExport.TabIndex = 5;
            btnExport.Text = "&Export to CSV...";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // BookLookupForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 527);
            Controls.Add(btnExport);
            Controls.Add(lblStatus);
            Controls.Add(dgvBooks);
            Controls.Add(btnBrowse);
            Controls.Add(txtFilePath);
            Controls.Add(lblFile);
            MinimumSize = new Size(640, 400);
            Name = "BookLookupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Open Library ISBN Lookup";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFile;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private DataGridView dgvBooks;
        private Label lblStatus;
        private Button btnExport;
    }
}
