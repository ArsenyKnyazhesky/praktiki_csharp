using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public string PhotoPath = "";

        public Form1()
        {
            InitializeComponent();
            comboBoxGender.Items.Clear();
            comboBoxGender.Items.Add("мужской");
            comboBoxGender.Items.Add("женский");
            comboBoxGender.SelectedIndex = 0;
            openFileDialog1.Filter = "Image Files|*.jpg;*.png";
            textBoxNote.Multiline = true;
        }

        private void buttonAddPhoto_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            PhotoPath = openFileDialog1.FileName;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSurname.Text) ||
                string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxPatronymic.Text) ||
                string.IsNullOrWhiteSpace(textBoxNote.Text) ||
                string.IsNullOrEmpty(PhotoPath))
            {
                MessageBox.Show("Заполните все поля и добавьте фотографию");
                return;
            }

            Form2 frm2 = new Form2();
            frm2.Show(this);
        }
    }
}