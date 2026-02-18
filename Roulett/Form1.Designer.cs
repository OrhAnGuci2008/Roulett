namespace Roulett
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
            btnDeposit = new TextBox();
            comboColor = new ComboBox();
            numBet = new NumericUpDown();
            btnSpin = new Button();
            lblResult = new Label();
            lblBalance = new Label();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)numBet).BeginInit();
            SuspendLayout();
            // 
            // btnDeposit
            // 
            btnDeposit.Font = new Font("Segoe UI", 20F);
            btnDeposit.Location = new Point(540, 249);
            btnDeposit.Margin = new Padding(3, 2, 3, 2);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(146, 43);
            btnDeposit.TabIndex = 0;
            btnDeposit.Text = "Deposit";
            btnDeposit.TextAlign = HorizontalAlignment.Center;
           
            // 
            // comboColor
            // 
            comboColor.Font = new Font("Segoe UI", 15F);
            comboColor.FormattingEnabled = true;
            comboColor.Items.AddRange(new object[] { "Red", "Black" });
            comboColor.Location = new Point(540, 336);
            comboColor.Margin = new Padding(3, 2, 3, 2);
            comboColor.Name = "comboColor";
            comboColor.Size = new Size(133, 36);
            comboColor.TabIndex = 1;
            comboColor.Text = "Color";
            // 
            // numBet
            // 
            numBet.Font = new Font("Segoe UI", 14F);
            numBet.Location = new Point(542, 510);
            numBet.Margin = new Padding(3, 2, 3, 2);
            numBet.Name = "numBet";
            numBet.Size = new Size(131, 32);
            numBet.TabIndex = 2;
            // 
            // btnSpin
            // 
            btnSpin.Font = new Font("Segoe UI", 9F);
            btnSpin.Location = new Point(569, 585);
            btnSpin.Margin = new Padding(3, 2, 3, 2);
            btnSpin.Name = "btnSpin";
            btnSpin.Size = new Size(82, 22);
            btnSpin.TabIndex = 3;
            btnSpin.Text = "Spin";
            btnSpin.UseVisualStyleBackColor = true;
            btnSpin.Click += btnSpin_Click;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 36F);
            lblResult.ForeColor = Color.White;
            lblResult.Location = new Point(329, 404);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(556, 71);
            lblResult.TabIndex = 4;
            lblResult.Text = "Result";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBalance
            // 
            lblBalance.Font = new Font("Segoe UI", 35F);
            lblBalance.ForeColor = Color.White;
            lblBalance.Location = new Point(494, 133);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(243, 64);
            lblBalance.TabIndex = 5;
            lblBalance.Text = "Balance";
            lblBalance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Playbill", 50F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Yellow;
            lblTitle.Location = new Point(12, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1193, 59);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Welcome To Roulette Game";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(1239, 655);
            Controls.Add(lblTitle);
            Controls.Add(lblBalance);
            Controls.Add(lblResult);
            Controls.Add(btnSpin);
            Controls.Add(numBet);
            Controls.Add(comboColor);
            Controls.Add(btnDeposit);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numBet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox btnDeposit;
        private ComboBox comboColor;
        private NumericUpDown numBet;
        private Button btnSpin;
        private Label lblResult;
        private Label lblBalance;
        private Label lblTitle;
    }
}
