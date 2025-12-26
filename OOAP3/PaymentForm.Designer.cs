namespace OOAP3
{
    partial class PaymentForm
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
            panel1 = new Panel();
            CVVTextBox = new TextBox();
            DateTextBox = new TextBox();
            CardNumberSenderTextBox = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            panel2 = new Panel();
            CardNumberReceiverTextBox = new TextBox();
            label8 = new Label();
            panel3 = new Panel();
            SumTextBox = new TextBox();
            SendButton = new Button();
            label2 = new Label();
            label3 = new Label();
            ExitLabel = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(34, 24);
            label1.Name = "label1";
            label1.Size = new Size(80, 25);
            label1.TabIndex = 0;
            label1.Text = "С карты";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(49, 44, 32);
            panel1.Controls.Add(CVVTextBox);
            panel1.Controls.Add(DateTextBox);
            panel1.Controls.Add(CardNumberSenderTextBox);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(64, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 167);
            panel1.TabIndex = 1;
            // 
            // CVVTextBox
            // 
            CVVTextBox.BackColor = Color.FromArgb(40, 29, 17);
            CVVTextBox.BorderStyle = BorderStyle.None;
            CVVTextBox.ForeColor = SystemColors.InactiveBorder;
            CVVTextBox.Location = new Point(184, 120);
            CVVTextBox.Name = "CVVTextBox";
            CVVTextBox.Size = new Size(85, 20);
            CVVTextBox.TabIndex = 5;
            // 
            // DateTextBox
            // 
            DateTextBox.BackColor = Color.FromArgb(40, 29, 17);
            DateTextBox.BorderStyle = BorderStyle.None;
            DateTextBox.ForeColor = SystemColors.InactiveBorder;
            DateTextBox.Location = new Point(16, 123);
            DateTextBox.Name = "DateTextBox";
            DateTextBox.Size = new Size(110, 20);
            DateTextBox.TabIndex = 4;
            // 
            // CardNumberSenderTextBox
            // 
            CardNumberSenderTextBox.BackColor = Color.FromArgb(40, 29, 17);
            CardNumberSenderTextBox.BorderStyle = BorderStyle.None;
            CardNumberSenderTextBox.ForeColor = SystemColors.InactiveBorder;
            CardNumberSenderTextBox.Location = new Point(16, 45);
            CardNumberSenderTextBox.Name = "CardNumberSenderTextBox";
            CardNumberSenderTextBox.Size = new Size(248, 20);
            CardNumberSenderTextBox.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(193, 91);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 2;
            label7.Text = "CVV-код";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(16, 91);
            label6.Name = "label6";
            label6.Size = new Size(110, 20);
            label6.TabIndex = 1;
            label6.Text = "Срок действия";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(16, 12);
            label5.Name = "label5";
            label5.Size = new Size(102, 20);
            label5.TabIndex = 0;
            label5.Text = "Номер карты";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(49, 44, 32);
            panel2.Controls.Add(CardNumberReceiverTextBox);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(64, 289);
            panel2.Name = "panel2";
            panel2.Size = new Size(288, 89);
            panel2.TabIndex = 2;
            // 
            // CardNumberReceiverTextBox
            // 
            CardNumberReceiverTextBox.BackColor = Color.FromArgb(40, 29, 17);
            CardNumberReceiverTextBox.BorderStyle = BorderStyle.None;
            CardNumberReceiverTextBox.ForeColor = SystemColors.InactiveBorder;
            CardNumberReceiverTextBox.Location = new Point(16, 44);
            CardNumberReceiverTextBox.Name = "CardNumberReceiverTextBox";
            CardNumberReceiverTextBox.Size = new Size(248, 20);
            CardNumberReceiverTextBox.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(16, 11);
            label8.Name = "label8";
            label8.Size = new Size(102, 20);
            label8.TabIndex = 0;
            label8.Text = "Номер карты";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(49, 44, 32);
            panel3.Controls.Add(SumTextBox);
            panel3.Location = new Point(64, 419);
            panel3.Name = "panel3";
            panel3.Size = new Size(137, 53);
            panel3.TabIndex = 3;
            // 
            // SumTextBox
            // 
            SumTextBox.BackColor = Color.FromArgb(40, 29, 17);
            SumTextBox.BorderStyle = BorderStyle.None;
            SumTextBox.ForeColor = SystemColors.InactiveBorder;
            SumTextBox.Location = new Point(6, 18);
            SumTextBox.Name = "SumTextBox";
            SumTextBox.Size = new Size(125, 20);
            SumTextBox.TabIndex = 0;
            // 
            // SendButton
            // 
            SendButton.BackColor = Color.FromArgb(219, 160, 0);
            SendButton.FlatStyle = FlatStyle.Popup;
            SendButton.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            SendButton.ForeColor = SystemColors.ButtonHighlight;
            SendButton.Location = new Point(59, 490);
            SendButton.Margin = new Padding(0);
            SendButton.Name = "SendButton";
            SendButton.Size = new Size(293, 42);
            SendButton.TabIndex = 4;
            SendButton.Text = "Перевести";
            SendButton.UseVisualStyleBackColor = false;
            SendButton.Click += SendButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(34, 252);
            label2.Name = "label2";
            label2.Size = new Size(167, 25);
            label2.TabIndex = 5;
            label2.Text = "Карта получателя";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(34, 391);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 6;
            label3.Text = "Сумма";
            // 
            // ExitLabel
            // 
            ExitLabel.AutoSize = true;
            ExitLabel.BackColor = Color.FromArgb(219, 160, 0);
            ExitLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            ExitLabel.Location = new Point(377, 9);
            ExitLabel.Name = "ExitLabel";
            ExitLabel.Size = new Size(30, 23);
            ExitLabel.TabIndex = 7;
            ExitLabel.Text = " Х ";
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 54, 42);
            ClientSize = new Size(419, 555);
            Controls.Add(ExitLabel);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(SendButton);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PaymentForm";
            Text = "PaymentForm";
            Load += PaymentForm_Load;
            MouseDown += PaymentForm_MouseDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button SendButton;
        private Label label2;
        private Label label3;
        private Label ExitLabel;
        private Label label5;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox CardNumberSenderTextBox;
        private TextBox CVVTextBox;
        private TextBox DateTextBox;
        private TextBox CardNumberReceiverTextBox;
        private TextBox SumTextBox;
    }
}