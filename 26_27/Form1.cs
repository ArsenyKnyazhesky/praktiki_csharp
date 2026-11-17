using System;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class SimpleNotepadForm : Form
    {
        public SimpleNotepadForm()
        {
            InitializeComponent();
        }

        private void menuFileNew_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "RTF files|*.rtf|Text files|*.txt|All files|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK && openFileDialog1.FileName.Length > 0)
            {
                try
                {
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
                catch
                {
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void MenuFileSaveAs()
        {
            saveFileDialog1.Filter = "RTF files|*.rtf";
            saveFileDialog1.FileName = "doc1.rtf";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK && saveFileDialog1.FileName.Length > 0)
            {
                richTextBox1.SaveFile(saveFileDialog1.FileName);
                this.Text = "Файл [" + saveFileDialog1.FileName + "]";
            }
        }

        private void menuFileSave_Click(object sender, EventArgs e)
        {
            MenuFileSaveAs();
        }

        private void menuFileSaveAs_Click(object sender, EventArgs e)
        {
            MenuFileSaveAs();
        }

        private void menuFilePrint_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(richTextBox1.Text, richTextBox1.Font, System.Drawing.Brushes.Black, 50, 50);
        }
    }
}