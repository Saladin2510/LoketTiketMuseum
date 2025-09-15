namespace PemesananTiketMuseum
{
   
    public partial class LoketTiketMuseum : Form
    {
        //daftar Tiket
        private Dictionary<string, int> daftarTiket = new Dictionary<string, int>()
        {
            { "Tiket Regular", 50000 },
            { "Tiket Exclusive", 120000 },
            { "Tiket Pelajar/Mahasiswa", 45000 },
        };

        // daftar pembayaran
        private List<string> daftarPembayaran = new List<string>()
        {
            "Tunai",
            "Kartu Kredit",
            "E-Wallet"
        };



        public LoketTiketMuseum()
        {
            InitializeComponent();

            cbTiket.Items.AddRange(daftarTiket.Keys.ToArray());
            cbPembayaran.Items.AddRange(daftarPembayaran.ToArray());

            cbTiket.SelectedIndex = 0; // Set default selection

            //NumericUpDown
            nudJml.Minimum = 0;
            nudJml.Maximum = 100;
            nudJml.Value = 0;

            //update otomatis
            nudJml.ValueChanged += (s, e) => UpdateTotalHarga();
            cbTiket.SelectedIndexChanged += (s, e) => UpdateTotalHarga();
        }

        private void UpdateTotalHarga()
        {
            if (cbTiket.SelectedItem != null)
            {
                string jenisTiket = cbTiket.SelectedItem.ToString();

                int hargaTiket = daftarTiket[jenisTiket];

                int jumlah = (int)nudJml.Value;
                int totalHarga = hargaTiket * jumlah;

                txtHargaTiket.Text = "Rp. " + hargaTiket.ToString();
                txtTotal.Text = "Rp. " + totalHarga.ToString();

                if (jenisTiket == "Tiket Regular")
                {
                    txtKetTiket.Text = "Tiket Regular memberikan akses standar ke semua pameran dan fasilitas museum.";
                }
                else if (jenisTiket == "Tiket Exclusive")
                {
                    txtKetTiket.Text = "Tiket Exclusive memberikan akses VIP, termasuk tur pribadi dan akses ke area terbatas.";
                }
                else if (jenisTiket == "Tiket Pelajar/Mahasiswa")
                {
                    txtKetTiket.Text = "Tiket Pelajar/Mahasiswa memberikan diskon khusus untuk pelajar dan mahasiswa dengan menunjukkan kartu identitas.";
                }
            }
            
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if (cbTiket.SelectedItem == null || nudJml.Value == 0)
            {
                MessageBox.Show("Pilih jenis tiket dan jumlah tiket terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string namaPemesan = txtNamaPemesan.Text;
            string jenisTiket = cbTiket.SelectedItem.ToString();
            string metodePembayaran = cbPembayaran.SelectedItem.ToString();


            int hargaTiket = daftarTiket[jenisTiket];

            int jumlah = (int)nudJml.Value;

            int totalHarga = 0;
            string totalText = txtTotal.Text.Replace("Rp. ", "").Trim();
            int.TryParse(totalText, out totalHarga);


            int bayar = 0;
            int.TryParse(txtBayar.Text, out bayar);

            // Perkondisian Metode Pembayaran
            if (cbPembayaran.SelectedItem == null)
            {
                MessageBox.Show("Pilih metode pembayaran terlebih dahulu.",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            switch (metodePembayaran)
            {
                case "Kartu Kredit":
                case "E-Wallet":
                    if (bayar != totalHarga)
                    {
                        MessageBox.Show($"{metodePembayaran} harus sama dengan total harga.",
                                        "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show("Pembayaran berhasil!", "Sukses",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MessageBox.Show(
                        "Terima Kasih Telah Memesan Tiket di Museum Kami\n\n" +
                        $"Nama Pemesan      : {namaPemesan}\n" +
                        $"Jenis Tiket       : {jenisTiket}\n" +
                        $"Jumlah Tiket      : {jumlah}\n" +
                        $"Harga per Tiket   : Rp. {hargaTiket}\n" +
                        $"Metode Pembayaran : {metodePembayaran}\n" +
                        $"Total Pembayaran  : {txtTotal.Text}",
                        "Konfirmasi Pemesanan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    break;

                case "Tunai":
                    if (bayar < totalHarga)
                    {
                        MessageBox.Show("Pembayaran tunai tidak mencukupi total harga.",
                                        "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int kembalian = bayar - totalHarga;

                    MessageBox.Show("Pembayaran berhasil! Kembalian Anda: Rp. " + kembalian,
                                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MessageBox.Show(
                        "Terima Kasih Telah Memesan Tiket di Museum Kami\n\n" +
                        $"Nama Pemesan      : {namaPemesan}\n" +
                        $"Jenis Tiket       : {jenisTiket}\n" +
                        $"Jumlah Tiket      : {jumlah}\n" +
                        $"Harga per Tiket   : Rp. {hargaTiket}\n" +
                        $"Metode Pembayaran : {metodePembayaran}\n" +
                        $"Total Pembayaran  : {txtTotal.Text}\n" +
                        $"Jumlah Bayar      : Rp. {bayar}\n" +
                        $"Kembalian         : Rp. {kembalian}",
                        "Konfirmasi Pemesanan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    break;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

    }
}
