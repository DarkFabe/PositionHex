namespace PositionHex
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnConnect = new Button();
            lblStatus = new Label();
            txtHexOutput = new TextBox();
            lblHexTitle = new Label();
            txtHexOutput2 = new TextBox();
            lblHexTitle2 = new Label();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(35, 55);
            btnConnect.Margin = new Padding(3, 4, 3, 4);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(114, 40);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "Conectar";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(182, 65);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(149, 20);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Estado: Desactivado";
            lblStatus.Click += lblStatus_Click;
            // 
            // txtHexOutput
            // 
            txtHexOutput.BackColor = Color.White;
            txtHexOutput.Font = new Font("Consolas", 10F);
            txtHexOutput.Location = new Point(35, 132);
            txtHexOutput.Margin = new Padding(3, 4, 3, 4);
            txtHexOutput.Multiline = true;
            txtHexOutput.Name = "txtHexOutput";
            txtHexOutput.ReadOnly = true;
            txtHexOutput.Size = new Size(327, 30);
            txtHexOutput.TabIndex = 3;
            txtHexOutput.WordWrap = false;
            // 
            // lblHexTitle
            // 
            lblHexTitle.AutoSize = true;
            lblHexTitle.BackColor = Color.Transparent;
            lblHexTitle.ForeColor = SystemColors.Control;
            lblHexTitle.Location = new Point(35, 105);
            lblHexTitle.Name = "lblHexTitle";
            lblHexTitle.Size = new Size(125, 20);
            lblHexTitle.TabIndex = 2;
            lblHexTitle.Text = "Cordenadas Hex :";
            // 
            // txtHexOutput2
            // 
            txtHexOutput2.BackColor = Color.White;
            txtHexOutput2.Font = new Font("Consolas", 10F);
            txtHexOutput2.Location = new Point(35, 195);
            txtHexOutput2.Margin = new Padding(3, 4, 3, 4);
            txtHexOutput2.Multiline = true;
            txtHexOutput2.Name = "txtHexOutput2";
            txtHexOutput2.ReadOnly = true;
            txtHexOutput2.Size = new Size(327, 30);
            txtHexOutput2.TabIndex = 5;
            txtHexOutput2.WordWrap = false;
            // 
            // lblHexTitle2
            // 
            lblHexTitle2.AutoSize = true;
            lblHexTitle2.BackColor = Color.Transparent;
            lblHexTitle2.ForeColor = SystemColors.Control;
            lblHexTitle2.Location = new Point(35, 170);
            lblHexTitle2.Name = "lblHexTitle2";
            lblHexTitle2.Size = new Size(151, 20);
            lblHexTitle2.TabIndex = 4;
            lblHexTitle2.Text = "Starpoint Player Hex :";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.Label;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(398, 264);
            Controls.Add(txtHexOutput);
            Controls.Add(txtHexOutput2);
            Controls.Add(lblHexTitle);
            Controls.Add(lblHexTitle2);
            Controls.Add(lblStatus);
            Controls.Add(btnConnect);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PositionHex by Fabeta";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtHexOutput;
        private System.Windows.Forms.Label lblHexTitle;
        private System.Windows.Forms.TextBox txtHexOutput2;
        private System.Windows.Forms.Label lblHexTitle2;

    }
}
