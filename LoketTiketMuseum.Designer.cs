namespace PemesananTiketMuseum
{
    partial class LoketTiketMuseum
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoketTiketMuseum));
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            groupBox1 = new GroupBox();
            btnClear = new Button();
            btnBayar = new Button();
            groupBox3 = new GroupBox();
            label11 = new Label();
            txtBayar = new TextBox();
            txtTotal = new TextBox();
            cbPembayaran = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            nudJml = new NumericUpDown();
            txtNamaPemesan = new TextBox();
            groupBox2 = new GroupBox();
            txtKetTiket = new TextBox();
            txtHargaTiket = new TextBox();
            cbTiket = new ComboBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudJml).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Papyrus", 20F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(436, 88);
            label1.Name = "label1";
            label1.Size = new Size(383, 64);
            label1.TabIndex = 0;
            label1.Text = "LOKET TIKET";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Papyrus", 20F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(520, 173);
            label2.Name = "label2";
            label2.Size = new Size(520, 64);
            label2.TabIndex = 1;
            label2.Text = "MUSEUM LUKISAN ";
            label2.Click += label2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1046, 44);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(128, 193);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 55);
            label3.Name = "label3";
            label3.Size = new Size(189, 37);
            label3.TabIndex = 3;
            label3.Text = "Nama Pemesan";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(40, 57);
            label4.Name = "label4";
            label4.Size = new Size(169, 37);
            label4.TabIndex = 4;
            label4.Text = "Tiket Museum";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 55);
            label5.Name = "label5";
            label5.Size = new Size(71, 37);
            label5.TabIndex = 5;
            label5.Text = "Total";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(114, 115);
            label6.Name = "label6";
            label6.Size = new Size(81, 37);
            label6.TabIndex = 6;
            label6.Text = "untuk";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(286, 115);
            label7.Name = "label7";
            label7.Size = new Size(82, 37);
            label7.TabIndex = 7;
            label7.Text = "orang";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(btnBayar);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(nudJml);
            groupBox1.Controls.Add(txtNamaPemesan);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Location = new Point(274, 276);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(689, 880);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Pemesanan";
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Rubik", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(141, 783);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(163, 58);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBayar
            // 
            btnBayar.Font = new Font("Rubik", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBayar.Location = new Point(392, 783);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(163, 58);
            btnBayar.TabIndex = 13;
            btnBayar.Text = "Bayar";
            btnBayar.UseVisualStyleBackColor = true;
            btnBayar.Click += btnBayar_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(txtBayar);
            groupBox3.Controls.Add(txtTotal);
            groupBox3.Controls.Add(cbPembayaran);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label5);
            groupBox3.Location = new Point(46, 508);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(598, 255);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Metode Pembayaran";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(33, 186);
            label11.Name = "label11";
            label11.Size = new Size(213, 37);
            label11.TabIndex = 15;
            label11.Text = "Masukan Nominal";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBayar
            // 
            txtBayar.Font = new Font("Rubik", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBayar.Location = new Point(257, 183);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(283, 45);
            txtBayar.TabIndex = 12;
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Rubik", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotal.Location = new Point(257, 55);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(283, 45);
            txtTotal.TabIndex = 11;
            // 
            // cbPembayaran
            // 
            cbPembayaran.Font = new Font("Rubik", 9.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPembayaran.FormattingEnabled = true;
            cbPembayaran.Location = new Point(257, 116);
            cbPembayaran.Name = "cbPembayaran";
            cbPembayaran.Size = new Size(285, 38);
            cbPembayaran.TabIndex = 10;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(35, 117);
            label9.Name = "label9";
            label9.Size = new Size(156, 37);
            label9.TabIndex = 9;
            label9.Text = "Pembayaran";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Rubik", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(392, 124);
            label8.Name = "label8";
            label8.Size = new Size(263, 24);
            label8.TabIndex = 11;
            label8.Text = "sudah temasuk anak >3 tahun";
            label8.Click += label8_Click;
            // 
            // nudJml
            // 
            nudJml.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudJml.Location = new Point(218, 116);
            nudJml.Name = "nudJml";
            nudJml.Size = new Size(53, 36);
            nudJml.TabIndex = 10;
            // 
            // txtNamaPemesan
            // 
            txtNamaPemesan.BackColor = SystemColors.Window;
            txtNamaPemesan.Font = new Font("Rubik", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNamaPemesan.Location = new Point(217, 55);
            txtNamaPemesan.Name = "txtNamaPemesan";
            txtNamaPemesan.PlaceholderText = "masukan nama pemesan";
            txtNamaPemesan.Size = new Size(418, 36);
            txtNamaPemesan.TabIndex = 9;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtKetTiket);
            groupBox2.Controls.Add(txtHargaTiket);
            groupBox2.Controls.Add(cbTiket);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(41, 201);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(603, 290);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pemesanan Tiket";
            // 
            // txtKetTiket
            // 
            txtKetTiket.Font = new Font("Rubik", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKetTiket.Location = new Point(264, 114);
            txtKetTiket.Multiline = true;
            txtKetTiket.Name = "txtKetTiket";
            txtKetTiket.ReadOnly = true;
            txtKetTiket.Size = new Size(283, 114);
            txtKetTiket.TabIndex = 7;
            // 
            // txtHargaTiket
            // 
            txtHargaTiket.Font = new Font("Rubik", 9.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHargaTiket.Location = new Point(264, 239);
            txtHargaTiket.Name = "txtHargaTiket";
            txtHargaTiket.ReadOnly = true;
            txtHargaTiket.Size = new Size(283, 31);
            txtHargaTiket.TabIndex = 6;
            // 
            // cbTiket
            // 
            cbTiket.Font = new Font("Rubik", 9.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTiket.FormattingEnabled = true;
            cbTiket.Location = new Point(264, 57);
            cbTiket.Name = "cbTiket";
            cbTiket.Size = new Size(285, 38);
            cbTiket.TabIndex = 5;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(34, 778);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(204, 160);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(995, 442);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(191, 154);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // LoketTiketMuseum
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1214, 1258);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LoketTiketMuseum";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudJml).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private GroupBox groupBox1;
        private TextBox txtNamaPemesan;
        private GroupBox groupBox2;
        private Label label8;
        private NumericUpDown nudJml;
        private ComboBox cbTiket;
        private TextBox txtHargaTiket;
        private TextBox txtKetTiket;
        private GroupBox groupBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private ComboBox cbPembayaran;
        private Label label9;
        private TextBox txtBayar;
        private TextBox txtTotal;
        private Label label11;
        private Button btnClear;
        private Button btnBayar;
    }
}
