namespace WinMenu
{
    partial class CreateUserForm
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
            label1 = new Label();
            txtLastName = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            txtImage = new TextBox();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            bpImage = new PictureBox();
            btnSelect = new Button();
            btnCreate = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)bpImage).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(130, 32);
            label1.TabIndex = 0;
            label1.Text = "Прізвище";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(12, 55);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(393, 39);
            txtLastName.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 132);
            txtName.Name = "txtName";
            txtName.Size = new Size(393, 39);
            txtName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(12, 97);
            label2.Name = "label2";
            label2.Size = new Size(62, 32);
            label2.TabIndex = 2;
            label2.Text = "Ім'я";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(12, 209);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(393, 39);
            txtPhone.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(12, 174);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 4;
            label3.Text = "Телефон";
            // 
            // txtImage
            // 
            txtImage.Location = new Point(12, 286);
            txtImage.Name = "txtImage";
            txtImage.Size = new Size(393, 39);
            txtImage.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(12, 251);
            label4.Name = "label4";
            label4.Size = new Size(233, 32);
            label4.TabIndex = 6;
            label4.Text = "Електронна пошта";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(452, 20);
            label5.Name = "label5";
            label5.Size = new Size(75, 32);
            label5.TabIndex = 9;
            label5.Text = "Фото";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(452, 55);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(393, 39);
            textBox1.TabIndex = 12;
            // 
            // bpImage
            // 
            bpImage.Location = new Point(442, 109);
            bpImage.Name = "bpImage";
            bpImage.Size = new Size(262, 216);
            bpImage.TabIndex = 11;
            bpImage.TabStop = false;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(738, 109);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(161, 84);
            btnSelect.TabIndex = 13;
            btnSelect.Text = "Обрати фото";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(227, 420);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(174, 58);
            btnCreate.TabIndex = 14;
            btnCreate.Text = "Створити ✅\r\n";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(407, 420);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(197, 58);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Скасувати❌\r\n";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // CreateUserForm
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 576);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(btnSelect);
            Controls.Add(textBox1);
            Controls.Add(bpImage);
            Controls.Add(label5);
            Controls.Add(txtImage);
            Controls.Add(label4);
            Controls.Add(txtPhone);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(txtLastName);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Margin = new Padding(4);
            Name = "CreateUserForm";
            Text = "Створити користувача";
            ((System.ComponentModel.ISupportInitialize)bpImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtLastName;
        private TextBox txtName;
        private Label label2;
        private TextBox txtPhone;
        private Label label3;
        private TextBox txtImage;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private PictureBox bpImage;
        private Button btnSelect;
        private Button btnCreate;
        private Button btnCancel;
    }
}