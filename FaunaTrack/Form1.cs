
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FaunaTrack
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			

			string iconPath = Path.Combine(
				AppContext.BaseDirectory,
				"HayvanBakim.ico");

			if (File.Exists(iconPath))
				Icon = new Icon(iconPath);


			// Ortam Takibi butonunu yazısından bul ve bağla
			Button? ortamButton = TumKontrolleriGetir(this)
				.OfType<Button>()
				.FirstOrDefault(b =>
					b.Text.Contains(
						"Ortam",
						StringComparison.OrdinalIgnoreCase));

			if (ortamButton != null)
			{
				ortamButton.Click -= OrtamTakibi_Click;
				ortamButton.Click += OrtamTakibi_Click;
			}
		}

		private List<Control> TumKontrolleriGetir(Control parent)
		{
			List<Control> liste = new List<Control>();

			foreach (Control control in parent.Controls)
			{
				liste.Add(control);
				liste.AddRange(TumKontrolleriGetir(control));
			}

			return liste;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			using (HayvanlarForm form = new HayvanlarForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			using (BeslenmeTakibiForm form = new BeslenmeTakibiForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			using (BakimTakvimiForm form = new BakimTakvimiForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button4_Click_1(object sender, EventArgs e)
		{
			using (SaglikKayitlariForm form =
				new SaglikKayitlariForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			using (SuTakibiForm form = new SuTakibiForm())
			{
				form.ShowDialog(this);
			}
		}

		private void OrtamTakibi_Click(object? sender, EventArgs e)
		{
			using (OrtamTakibi form = new OrtamTakibi())
			{
				form.ShowDialog(this);
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			using (UremeYavruForm form = new UremeYavruForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			using (YemStokForm form = new YemStokForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button9_Click(object sender, EventArgs e)
		{
			using (HijyenForm form = new HijyenForm())
			{
				form.ShowDialog(this);
			}
		}

		private void button10_Click(object sender, EventArgs e)
		{
			using (GelisimFotografForm form = new GelisimFotografForm())
			{
				form.ShowDialog(this);
			}
		}
	}
}
