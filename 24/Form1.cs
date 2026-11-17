using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public static bool isAllowed = false;
        char[] colorChars = { 'Y', 'R', 'G', 'B' };
        int[] formSizes = { 300, 150, 200, 250 };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (isAllowed)
            {
                isAllowed = false;
                button1.Text = "Разрешить изменение!";
            }
            else
            {
                isAllowed = true;
                button1.Text = "Запретить изменение!";
            }
        }

        private void ChangeColorHandler(object sender, MyEA e)
        {
            switch (e.ch)
            {
                case 'Y':
                    this.BackColor = Color.Yellow;
                    this.Height = formSizes[0];
                    this.Width = 350 + formSizes[0];
                    break;
                case 'R':
                    this.BackColor = Color.Red;
                    this.Height = formSizes[1];
                    this.Width = 350 + formSizes[1];
                    break;
                case 'G':
                    this.BackColor = Color.Green;
                    this.Height = formSizes[2];
                    this.Width = 350 + formSizes[2];
                    break;
                case 'B':
                    this.BackColor = Color.Blue;
                    this.Height = formSizes[3];
                    this.Width = 350 + formSizes[3];
                    break;
                default:
                    break;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MyEH handler = new MyEH();
            int idx = comboBox1.SelectedIndex;
            MyEA args = new MyEA();
            args.ch = colorChars[idx];
            args.htw = formSizes[idx];

            if (isAllowed)
                handler.Ez += ChangeColorHandler;
            else
                handler.Ez -= ChangeColorHandler;

            handler.OnEz(args);
        }

        private void btnYellow_Click(object sender, EventArgs e)
        {
            MyEH handler = new MyEH();
            MyEA args = new MyEA();
            args.ch = 'Y';
            args.htw = formSizes[0];
            handler.Ez += ChangeColorHandler;
            handler.OnEz(args);
        }
    }

    class MyEA : EventArgs
    {
        public char ch;
        public int htw;
    }

    class MyEH
    {
        public event EventHandler<MyEA> Ez;
        public void OnEz(MyEA c)
        {
            if (Ez != null) Ez(this, c);
        }
    }
}