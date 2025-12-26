namespace OOAP3
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            ExitLabel = new Label();
            SelectCardComboBox = new ComboBox();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            CardNumberTextBox = new TextBox();
            EnterButton = new Button();
            label3 = new Label();
            label2 = new Label();
            AddButton = new Button();
            PaymentSystemComboBox = new ComboBox();
            label1 = new Label();
            RefreshButton = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(79, 74, 62);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(ExitLabel);
            panel1.Location = new Point(-2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(689, 42);
            panel1.TabIndex = 0;
            panel1.MouseDown += panel1_MouseDown;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(55, 52);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // ExitLabel
            // 
            ExitLabel.AutoSize = true;
            ExitLabel.BackColor = Color.FromArgb(219, 160, 0);
            ExitLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ExitLabel.ForeColor = Color.Black;
            ExitLabel.Location = new Point(642, 8);
            ExitLabel.Name = "ExitLabel";
            ExitLabel.Size = new Size(30, 23);
            ExitLabel.TabIndex = 3;
            ExitLabel.Text = " X ";
            ExitLabel.Click += ExitLabel_Click;
            // 
            // SelectCardComboBox
            // 
            SelectCardComboBox.BackColor = Color.FromArgb(40, 29, 17);
            SelectCardComboBox.FlatStyle = FlatStyle.Popup;
            SelectCardComboBox.ForeColor = Color.White;
            SelectCardComboBox.FormattingEnabled = true;
            SelectCardComboBox.Location = new Point(242, 70);
            SelectCardComboBox.Margin = new Padding(0);
            SelectCardComboBox.Name = "SelectCardComboBox";
            SelectCardComboBox.Size = new Size(181, 28);
            SelectCardComboBox.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(49, 44, 32);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(CardNumberTextBox);
            panel2.Controls.Add(EnterButton);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(82, 282);
            panel2.Name = "panel2";
            panel2.Size = new Size(326, 147);
            panel2.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(17, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(51, 33);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // CardNumberTextBox
            // 
            CardNumberTextBox.BackColor = Color.FromArgb(40, 29, 17);
            CardNumberTextBox.BorderStyle = BorderStyle.None;
            CardNumberTextBox.ForeColor = SystemColors.Window;
            CardNumberTextBox.Location = new Point(33, 100);
            CardNumberTextBox.Name = "CardNumberTextBox";
            CardNumberTextBox.Size = new Size(190, 20);
            CardNumberTextBox.TabIndex = 2;
            // 
            // EnterButton
            // 
            EnterButton.BackColor = Color.FromArgb(85, 79, 62);
            EnterButton.FlatStyle = FlatStyle.Popup;
            EnterButton.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            EnterButton.ForeColor = SystemColors.ButtonHighlight;
            EnterButton.Location = new Point(246, 94);
            EnterButton.Name = "EnterButton";
            EnterButton.Size = new Size(41, 29);
            EnterButton.TabIndex = 1;
            EnterButton.Text = ">";
            EnterButton.UseVisualStyleBackColor = false;
            EnterButton.Click += EnterButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(89, 12);
            label3.Name = "label3";
            label3.Size = new Size(149, 23);
            label3.TabIndex = 0;
            label3.Text = "Перевод на карту";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(156, 70);
            label2.Name = "label2";
            label2.Size = new Size(72, 28);
            label2.TabIndex = 3;
            label2.Text = "Карты:";
            // 
            // AddButton
            // 
            AddButton.BackColor = Color.FromArgb(219, 160, 0);
            AddButton.FlatStyle = FlatStyle.Popup;
            AddButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AddButton.Location = new Point(440, 70);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(95, 28);
            AddButton.TabIndex = 4;
            AddButton.Text = "Добавить";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            // 
            // PaymentSystemComboBox
            // 
            PaymentSystemComboBox.BackColor = Color.FromArgb(40, 29, 17);
            PaymentSystemComboBox.FlatStyle = FlatStyle.Popup;
            PaymentSystemComboBox.ForeColor = SystemColors.InactiveBorder;
            PaymentSystemComboBox.FormattingEnabled = true;
            PaymentSystemComboBox.Items.AddRange(new object[] { "PayPal", "Sberbank", "AliPay" });
            PaymentSystemComboBox.Location = new Point(460, 316);
            PaymentSystemComboBox.Name = "PaymentSystemComboBox";
            PaymentSystemComboBox.Size = new Size(169, 28);
            PaymentSystemComboBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(460, 282);
            label1.Name = "label1";
            label1.Size = new Size(169, 23);
            label1.TabIndex = 6;
            label1.Text = "Платежная система:";
            // 
            // RefreshButton
            // 
            RefreshButton.Image = (Image)resources.GetObject("RefreshButton.Image");
            RefreshButton.Location = new Point(637, 59);
            RefreshButton.Name = "RefreshButton";
            RefreshButton.Size = new Size(33, 29);
            RefreshButton.TabIndex = 7;
            RefreshButton.Text = " ";
            RefreshButton.UseVisualStyleBackColor = true;
            RefreshButton.Click += RefreshButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 54, 42);
            ClientSize = new Size(686, 450);
            Controls.Add(RefreshButton);
            Controls.Add(label1);
            Controls.Add(PaymentSystemComboBox);
            Controls.Add(AddButton);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(SelectCardComboBox);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            Text = "Form1";
            MouseDown += MainForm_MouseDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ComboBox SelectCardComboBox;
        private Panel panel2;
        private Label ExitLabel;
        private Label label2;
        private Button AddButton;
        private Label label3;
        private Button EnterButton;
        private TextBox CardNumberTextBox;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private ComboBox PaymentSystemComboBox;
        private Label label1;
        private Button RefreshButton;
    }
}