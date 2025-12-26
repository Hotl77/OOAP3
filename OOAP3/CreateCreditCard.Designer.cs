namespace OOAP3
{
    partial class CreateCreditCard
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
            panel1 = new Panel();
            label4 = new Label();
            PinCodeNumeric = new NumericUpDown();
            CreateButton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ExitLabel = new Label();
            TypeComboBox = new ComboBox();
            PaySystemComboBox = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PinCodeNumeric).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(219, 160, 0);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(49, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 58);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.AliceBlue;
            label4.Location = new Point(31, 11);
            label4.Name = "label4";
            label4.Size = new Size(183, 32);
            label4.TabIndex = 0;
            label4.Text = "Создайте карту";
            // 
            // PinCodeNumeric
            // 
            PinCodeNumeric.BackColor = Color.FromArgb(26, 20, 5);
            PinCodeNumeric.ForeColor = SystemColors.InactiveBorder;
            PinCodeNumeric.Location = new Point(49, 335);
            PinCodeNumeric.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            PinCodeNumeric.Name = "PinCodeNumeric";
            PinCodeNumeric.Size = new Size(247, 27);
            PinCodeNumeric.TabIndex = 3;
            PinCodeNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // CreateButton
            // 
            CreateButton.BackColor = Color.FromArgb(219, 160, 0);
            CreateButton.FlatStyle = FlatStyle.Popup;
            CreateButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            CreateButton.Location = new Point(49, 391);
            CreateButton.Margin = new Padding(0);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(247, 48);
            CreateButton.TabIndex = 4;
            CreateButton.Text = "Создать";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(49, 128);
            label1.Name = "label1";
            label1.Size = new Size(90, 23);
            label1.TabIndex = 5;
            label1.Text = "Тип карты";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(49, 213);
            label2.Name = "label2";
            label2.Size = new Size(165, 23);
            label2.TabIndex = 6;
            label2.Text = "Платежная система";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(49, 296);
            label3.Name = "label3";
            label3.Size = new Size(72, 23);
            label3.TabIndex = 7;
            label3.Text = "PIN-код";
            // 
            // ExitLabel
            // 
            ExitLabel.AutoSize = true;
            ExitLabel.BackColor = Color.White;
            ExitLabel.ForeColor = Color.Black;
            ExitLabel.Location = new Point(311, 9);
            ExitLabel.Name = "ExitLabel";
            ExitLabel.Size = new Size(26, 20);
            ExitLabel.TabIndex = 8;
            ExitLabel.Text = " Х ";
            ExitLabel.Click += ExitLabel_Click;
            // 
            // TypeComboBox
            // 
            TypeComboBox.BackColor = Color.FromArgb(26, 20, 5);
            TypeComboBox.FlatStyle = FlatStyle.Popup;
            TypeComboBox.ForeColor = SystemColors.InactiveBorder;
            TypeComboBox.FormattingEnabled = true;
            TypeComboBox.Items.AddRange(new object[] { "дебетовая", "кредитная" });
            TypeComboBox.Location = new Point(49, 165);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(247, 28);
            TypeComboBox.TabIndex = 9;
            // 
            // PaySystemComboBox
            // 
            PaySystemComboBox.BackColor = Color.FromArgb(26, 20, 5);
            PaySystemComboBox.ForeColor = SystemColors.InactiveBorder;
            PaySystemComboBox.FormattingEnabled = true;
            PaySystemComboBox.Items.AddRange(new object[] { "AliPay", "PayPal", "Sberbank" });
            PaySystemComboBox.Location = new Point(49, 255);
            PaySystemComboBox.Name = "PaySystemComboBox";
            PaySystemComboBox.Size = new Size(250, 28);
            PaySystemComboBox.TabIndex = 10;
            // 
            // CreateCreditCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 20, 5);
            ClientSize = new Size(349, 495);
            Controls.Add(PaySystemComboBox);
            Controls.Add(TypeComboBox);
            Controls.Add(ExitLabel);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CreateButton);
            Controls.Add(PinCodeNumeric);
            Controls.Add(panel1);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Name = "CreateCreditCard";
            Text = "CreateCreditCardcs";
            MouseDown += CreateCreditCard_MouseDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PinCodeNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private NumericUpDown PinCodeNumeric;
        private Button CreateButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label ExitLabel;
        private ComboBox TypeComboBox;
        private ComboBox PaySystemComboBox;
    }
}