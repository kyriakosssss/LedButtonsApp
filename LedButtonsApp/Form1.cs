using System;
using System.Windows.Forms;

namespace LedButtonsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Φορτώνει το UI
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;  // Παίρνει το κουμπί που πατήθηκε
            string message = btn.Text;      // Παίρνει το κείμενο του κουμπιού

            // Προσωρινή δοκιμή
            MessageBox.Show("Αποστολή στο display:\n" + message);
        }
    }
}
