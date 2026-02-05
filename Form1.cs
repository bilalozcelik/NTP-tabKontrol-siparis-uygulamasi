using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tabKontrol_uygulaması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                txtBilgi.Text = "";
                txtBilgi.Text += txtAdSoyad.Text + "\r\n"
                    + txtTelefon.Text + "\r\n"
                    + txtAdres.Text + "\r\n";
                txtBilgi.Text += "-----------------\r\n";
                decimal hesap = 0;
                if (nCorba.Value > 0)
                {
                    hesap += nCorba.Value * 70;
                    txtBilgi.Text += "Çorba : " + (nCorba.Value * 70).ToString() + " TL\r\n";
                }
                if (nSalata.Value > 0)
                {
                    hesap += nSalata.Value * 100;
                    txtBilgi.Text += "Salata : " + (nSalata.Value * 100).ToString() + " TL\r\n";
                }
                if (nAnaYemek.Value > 0)
                {
                    hesap += nAnaYemek.Value * 150;
                    txtBilgi.Text += "Ana Yemek : " + (nAnaYemek.Value * 150).ToString() + " TL\r\n";
                }
                if (nTatli.Value > 0)
                {
                    hesap += nTatli.Value * 120;
                    txtBilgi.Text += "Tatlı : " + (nTatli.Value * 120).ToString() + " TL\r\n";
                }

                txtBilgi.Text += "-----------------\r\n";
                txtBilgi.Text += string.Format("Toplam: {0:C}",hesap);
            }
        }
    }
}
