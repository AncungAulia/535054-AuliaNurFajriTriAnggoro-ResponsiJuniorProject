namespace Responsi_Junpro_AuliaNurF
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNama = new TextBox();
            cmbProyek = new ComboBox();
            cmbKontrak = new ComboBox();
            label8 = new Label();
            txtFitur = new TextBox();
            label9 = new Label();
            label10 = new Label();
            txtBug = new TextBox();
            label11 = new Label();
            label12 = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label13 = new Label();
            dgv = new DataGridView();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 68);
            label1.Name = "label1";
            label1.Size = new Size(87, 15);
            label1.TabIndex = 0;
            label1.Text = "Data Developer";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 104);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 1;
            label2.Text = "Nama Developer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 137);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 2;
            label3.Text = "Pilih Proyek";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 167);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 3;
            label4.Text = "Status Kontrak";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(161, 104);
            label5.Name = "label5";
            label5.Size = new Size(10, 15);
            label5.TabIndex = 4;
            label5.Text = ":";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(161, 137);
            label6.Name = "label6";
            label6.Size = new Size(10, 15);
            label6.TabIndex = 5;
            label6.Text = ":";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(161, 167);
            label7.Name = "label7";
            label7.Size = new Size(10, 15);
            label7.TabIndex = 6;
            label7.Text = ":";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(177, 101);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(185, 23);
            txtNama.TabIndex = 7;
            // 
            // cmbProyek
            // 
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Location = new Point(177, 134);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(185, 23);
            cmbProyek.TabIndex = 8;
            // 
            // cmbKontrak
            // 
            cmbKontrak.FormattingEnabled = true;
            cmbKontrak.Location = new Point(177, 163);
            cmbKontrak.Name = "cmbKontrak";
            cmbKontrak.Size = new Size(185, 23);
            cmbKontrak.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(40, 205);
            label8.Name = "label8";
            label8.Size = new Size(70, 15);
            label8.TabIndex = 10;
            label8.Text = "Data Kinerja";
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(177, 240);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(185, 23);
            txtFitur.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(161, 243);
            label9.Name = "label9";
            label9.Size = new Size(10, 15);
            label9.TabIndex = 12;
            label9.Text = ":";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(40, 243);
            label10.Name = "label10";
            label10.Size = new Size(69, 15);
            label10.TabIndex = 11;
            label10.Text = "Fitur Selesai";
            // 
            // txtBug
            // 
            txtBug.Location = new Point(177, 269);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(185, 23);
            txtBug.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(161, 272);
            label11.Name = "label11";
            label11.Size = new Size(10, 15);
            label11.TabIndex = 15;
            label11.Text = ":";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(40, 272);
            label12.Name = "label12";
            label12.Size = new Size(69, 15);
            label12.TabIndex = 14;
            label12.Text = "Jumlah Bug";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(434, 104);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(316, 56);
            btnInsert.TabIndex = 17;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(434, 169);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(316, 56);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(434, 236);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(316, 56);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(40, 327);
            label13.Name = "label13";
            label13.Size = new Size(115, 15);
            label13.TabIndex = 20;
            label13.Text = "Daftar Performa Tim";
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(40, 352);
            dgv.Name = "dgv";
            dgv.Size = new Size(710, 172);
            dgv.TabIndex = 21;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(291, 33);
            label14.Name = "label14";
            label14.Size = new Size(204, 15);
            label14.TabIndex = 22;
            label14.Text = "Developer Team Performance Tracker";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 536);
            Controls.Add(label14);
            Controls.Add(dgv);
            Controls.Add(label13);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtBug);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(txtFitur);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(cmbKontrak);
            Controls.Add(cmbProyek);
            Controls.Add(txtNama);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNama;
        private ComboBox cmbProyek;
        private ComboBox cmbKontrak;
        private Label label8;
        private TextBox txtFitur;
        private Label label9;
        private Label label10;
        private TextBox txtBug;
        private Label label11;
        private Label label12;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label13;
        private DataGridView dgv;
        private Label label14;
    }
}
