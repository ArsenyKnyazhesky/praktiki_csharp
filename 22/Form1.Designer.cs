    namespace WindowsFormsApp1
    {
        partial class Form1
        {
            /// <summary>
            ///  Required designer variable.
            /// </summary>
            private System.ComponentModel.IContainer components = null;

            /// <summary>
            ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label6 = new Label();
            comboBoxGender = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            textBoxPatronymic = new TextBox();
            label5 = new Label();
            textBoxName = new TextBox();
            label4 = new Label();
            textBoxSurname = new TextBox();
            label3 = new Label();
            label1 = new Label();
            openFileDialog1 = new OpenFileDialog();
            groupBox2 = new GroupBox();
            label8 = new Label();
            textBoxNote = new TextBox();
            label7 = new Label();
            buttonAddPhoto = new Button();
            checkBoxAdult = new CheckBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            buttonDone = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(comboBoxGender);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(textBoxPatronymic);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBoxName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBoxSurname);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(-1, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(684, 154);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Личные данные";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(371, 66);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 14;
            label6.Text = "Пол";
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Мужской", "Женский" });
            comboBoxGender.Location = new Point(407, 63);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(121, 23);
            comboBoxGender.TabIndex = 13;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(467, 22);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(193, 23);
            dateTimePicker1.TabIndex = 12;
            // 
            // textBoxPatronymic
            // 
            textBoxPatronymic.Location = new Point(70, 98);
            textBoxPatronymic.Name = "textBoxPatronymic";
            textBoxPatronymic.Size = new Size(100, 23);
            textBoxPatronymic.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 101);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 10;
            label5.Text = "Отчество";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(70, 63);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(127, 23);
            textBoxName.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 66);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 8;
            label4.Text = "Имя";
            // 
            // textBoxSurname
            // 
            textBoxSurname.Location = new Point(70, 29);
            textBoxSurname.Name = "textBoxSurname";
            textBoxSurname.Size = new Size(100, 23);
            textBoxSurname.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(371, 25);
            label3.Name = "label3";
            label3.Size = new Size(90, 15);
            label3.TabIndex = 6;
            label3.Text = "Дата рождения";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 32);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Фамилия";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(textBoxNote);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(buttonAddPhoto);
            groupBox2.Controls.Add(checkBoxAdult);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(-1, 156);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(684, 107);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Дополнительная информация";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(283, 29);
            label8.Name = "label8";
            label8.Size = new Size(78, 15);
            label8.TabIndex = 5;
            label8.Text = "Примечание";
            // 
            // textBoxNote
            // 
            textBoxNote.Location = new Point(367, 26);
            textBoxNote.Multiline = true;
            textBoxNote.Name = "textBoxNote";
            textBoxNote.Size = new Size(298, 71);
            textBoxNote.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 29);
            label7.Name = "label7";
            label7.Size = new Size(75, 15);
            label7.TabIndex = 3;
            label7.Text = "Фотография";
            // 
            // buttonAddPhoto
            // 
            buttonAddPhoto.Location = new Point(87, 26);
            buttonAddPhoto.Name = "buttonAddPhoto";
            buttonAddPhoto.Size = new Size(75, 23);
            buttonAddPhoto.TabIndex = 2;
            buttonAddPhoto.Text = "Добавить";
            buttonAddPhoto.UseVisualStyleBackColor = true;
            buttonAddPhoto.Click += buttonAddPhoto_Click;
            // 
            // checkBoxAdult
            // 
            checkBoxAdult.AutoSize = true;
            checkBoxAdult.Location = new Point(150, 55);
            checkBoxAdult.Name = "checkBoxAdult";
            checkBoxAdult.Size = new Size(40, 19);
            checkBoxAdult.TabIndex = 1;
            checkBoxAdult.Text = "Да";
            checkBoxAdult.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 55);
            label2.Name = "label2";
            label2.Size = new Size(138, 15);
            label2.TabIndex = 0;
            label2.Text = "Совершеннолетний(яя)";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(buttonDone);
            groupBox3.Location = new Point(-1, 269);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(684, 105);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(585, 41);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(75, 23);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "Готово";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 374);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public GroupBox groupBox1;
            public Label label1;
            public OpenFileDialog openFileDialog1;
            public GroupBox groupBox2;
            public CheckBox checkBoxAdult;
            public Label label2;
            public Label label3;
            public TextBox textBoxName;
            public Label label4;
            public TextBox textBoxSurname;
            public TextBox textBoxPatronymic;
            public Label label5;
            public Label label6;
            public ComboBox comboBoxGender;
            public DateTimePicker dateTimePicker1;
            public Label label7;
            public Button buttonAddPhoto;
            public Label label8;
            public TextBox textBoxNote;
            public GroupBox groupBox3;
            public Button buttonDone;
        }
    }
