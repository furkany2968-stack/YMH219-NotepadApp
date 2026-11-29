using System.Drawing;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem dosyaToolStripMenuItem = null!;
        private ToolStripMenuItem kaydetToolStripMenuItem = null!;
        private ToolStripMenuItem yukleToolStripMenuItem = null!;
        private ToolStripMenuItem disaAktarToolStripMenuItem = null!;
        private ToolStripSeparator toolStripSeparator1 = null!;
        private ToolStripMenuItem cikisToolStripMenuItem = null!;

        private Label lblNotListesi = null!;
        private ListBox lstNotlar = null!;

        private Label lblBaslik = null!;
        private TextBox txtBaslik = null!;
        private Label lblTarihler = null!;
        private Label lblIcerik = null!;
        private RichTextBox rtbIcerik = null!;

        private Button btnYeni = null!;
        private Button btnKaydet = null!;
        private Button btnSil = null!;
        private Button btnDisaAktar = null!;

        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel lblDurum = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            dosyaToolStripMenuItem = new ToolStripMenuItem();
            kaydetToolStripMenuItem = new ToolStripMenuItem();
            yukleToolStripMenuItem = new ToolStripMenuItem();
            disaAktarToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cikisToolStripMenuItem = new ToolStripMenuItem();

            lblNotListesi = new Label();
            lstNotlar = new ListBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblTarihler = new Label();
            lblIcerik = new Label();
            rtbIcerik = new RichTextBox();

            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();

            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { dosyaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);

            // dosyaToolStripMenuItem
            dosyaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                kaydetToolStripMenuItem,
                yukleToolStripMenuItem,
                disaAktarToolStripMenuItem,
                toolStripSeparator1,
                cikisToolStripMenuItem
            });
            dosyaToolStripMenuItem.Text = "Dosya";

            kaydetToolStripMenuItem.Text = "Tümünü Kaydet";
            kaydetToolStripMenuItem.Click += kaydetToolStripMenuItem_Click;

            yukleToolStripMenuItem.Text = "Dosyadan Yükle";
            yukleToolStripMenuItem.Click += yukleToolStripMenuItem_Click;

            disaAktarToolStripMenuItem.Text = "Seçili Notu .txt Olarak Dışa Aktar";
            disaAktarToolStripMenuItem.Click += btnDisaAktar_Click;

            cikisToolStripMenuItem.Text = "Çıkış";
            cikisToolStripMenuItem.Click += cikisToolStripMenuItem_Click;

            // lblNotListesi
            lblNotListesi.AutoSize = true;
            lblNotListesi.Location = new Point(12, 36);
            lblNotListesi.Text = "Kayıtlı Notlar:";

            // lstNotlar
            lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(12, 58);
            lstNotlar.Size = new Size(230, 425);
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            // lblBaslik
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(260, 36);
            lblBaslik.Text = "Başlık:";

            // txtBaslik
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Location = new Point(260, 58);
            txtBaslik.Size = new Size(528, 27);

            // lblTarihler
            lblTarihler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTarihler.ForeColor = SystemColors.GrayText;
            lblTarihler.Location = new Point(260, 90);
            lblTarihler.Size = new Size(528, 20);
            lblTarihler.Text = "Oluşturma: - | Düzenleme: -";

            // lblIcerik
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(260, 115);
            lblIcerik.Text = "İçerik:";

            // rtbIcerik
            rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbIcerik.Location = new Point(260, 137);
            rtbIcerik.Size = new Size(528, 298);

            // btnYeni
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Location = new Point(260, 448);
            btnYeni.Size = new Size(110, 35);
            btnYeni.Text = "Yeni Not";
            btnYeni.Click += btnYeni_Click;

            // btnKaydet
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.Location = new Point(380, 448);
            btnKaydet.Size = new Size(125, 35);
            btnKaydet.Text = "Ekle / Güncelle";
            btnKaydet.Click += btnKaydet_Click;

            // btnSil
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Location = new Point(515, 448);
            btnSil.Size = new Size(100, 35);
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;

            // btnDisaAktar
            btnDisaAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDisaAktar.Location = new Point(625, 448);
            btnDisaAktar.Size = new Size(163, 35);
            btnDisaAktar.Text = ".txt Olarak Dışa Aktar";
            btnDisaAktar.Click += btnDisaAktar_Click;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 498);
            statusStrip1.Size = new Size(800, 22);
            lblDurum.Text = "Hazır";

            // Form1
            ClientSize = new Size(800, 520);
            MinimumSize = new Size(760, 450);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(rtbIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(lblTarihler);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lstNotlar);
            Controls.Add(lblNotListesi);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri Uygulaması (YMH 219)";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
