namespace WindowsFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelSurname = new Label();
            labelName = new Label();
            labelPatronymic = new Label();
            labelBirth = new Label();
            labelGender = new Label();
            labelAdult = new Label();
            buttonBack = new Button();
            pictureBox1 = new PictureBox();
            labelNote = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelSurname
            // 
            labelSurname.AutoSize = true;
            labelSurname.Location = new Point(11, 4);
            labelSurname.Name = "labelSurname";
            labelSurname.Size = new Size(0, 15);
            labelSurname.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 38);
            labelName.Name = "labelName";
            labelName.Size = new Size(0, 15);
            labelName.TabIndex = 1;
            // 
            // labelPatronymic
            // 
            labelPatronymic.AutoSize = true;
            labelPatronymic.Location = new Point(12, 64);
            labelPatronymic.Name = "labelPatronymic";
            labelPatronymic.Size = new Size(25, 15);
            labelPatronymic.TabIndex = 2;
            labelPatronymic.Text = "111";
            // 
            // labelBirth
            // 
            labelBirth.AutoSize = true;
            labelBirth.Location = new Point(178, 9);
            labelBirth.Name = "labelBirth";
            labelBirth.Size = new Size(25, 15);
            labelBirth.TabIndex = 3;
            labelBirth.Text = "111";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(178, 38);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(25, 15);
            labelGender.TabIndex = 4;
            labelGender.Text = "111";
            // 
            // labelAdult
            // 
            labelAdult.AutoSize = true;
            labelAdult.Location = new Point(178, 64);
            labelAdult.Name = "labelAdult";
            labelAdult.Size = new Size(25, 15);
            labelAdult.TabIndex = 5;
            labelAdult.Text = "111";
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(355, 241);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(198, 41);
            buttonBack.TabIndex = 6;
            buttonBack.Text = "Назад";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(355, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 223);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // labelNote
            // 
            labelNote.AutoSize = true;
            labelNote.Location = new Point(11, 134);
            labelNote.Name = "labelNote";
            labelNote.Size = new Size(25, 15);
            labelNote.TabIndex = 8;
            labelNote.Text = "111";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 329);
            Controls.Add(labelNote);
            Controls.Add(pictureBox1);
            Controls.Add(buttonBack);
            Controls.Add(labelAdult);
            Controls.Add(labelGender);
            Controls.Add(labelBirth);
            Controls.Add(labelPatronymic);
            Controls.Add(labelName);
            Controls.Add(labelSurname);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSurname;
        private Label labelName;
        private Label labelPatronymic;
        private Label labelBirth;
        private Label labelGender;
        private Label labelAdult;
        private Button buttonBack;
        private PictureBox pictureBox1;
        private Label labelNote;
    }
}