using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Form1 frm1 = this.Owner as Form1;
            if (frm1 == null) return;

            labelSurname.Text = frm1.textBoxSurname.Text;
            labelName.Text = frm1.textBoxName.Text;
            labelPatronymic.Text = frm1.textBoxPatronymic.Text;
            labelBirth.Text = frm1.dateTimePicker1.Value.ToShortDateString();
            labelGender.Text = frm1.comboBoxGender.SelectedItem.ToString();
            labelNote.Text = frm1.textBoxNote.Text;
            labelAdult.Text = frm1.checkBoxAdult.Checked ? "Совершеннолетний" : "";

            if (!string.IsNullOrEmpty(frm1.PhotoPath))
                pictureBox1.Image = (Bitmap)Bitmap.FromFile(frm1.PhotoPath);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}