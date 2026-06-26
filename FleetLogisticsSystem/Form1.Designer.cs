namespace FleetLogisticsSystem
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
            ListBox1 = new ListBox();
            btnInitialize = new Button();
            btnRun = new Button();
            rtbLog = new RichTextBox();
            SuspendLayout();
            // 
            // ListBox1
            // 
            ListBox1.Anchor = AnchorStyles.None;
            ListBox1.BackColor = SystemColors.Window;
            ListBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ListBox1.FormattingEnabled = true;
            ListBox1.Location = new Point(77, 42);
            ListBox1.Name = "ListBox1";
            ListBox1.Size = new Size(213, 109);
            ListBox1.TabIndex = 0;
            // 
            // btnInitialize
            // 
            btnInitialize.Anchor = AnchorStyles.None;
            btnInitialize.BackColor = SystemColors.ButtonShadow;
            btnInitialize.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnInitialize.Location = new Point(353, 42);
            btnInitialize.Name = "btnInitialize";
            btnInitialize.Size = new Size(230, 38);
            btnInitialize.TabIndex = 1;
            btnInitialize.Text = "Initialize Fleet Inventory";
            btnInitialize.UseVisualStyleBackColor = false;
            btnInitialize.Click += btnInitialize_Click;
            // 
            // btnRun
            // 
            btnRun.Anchor = AnchorStyles.None;
            btnRun.BackColor = SystemColors.ButtonShadow;
            btnRun.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRun.Location = new Point(353, 113);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(230, 38);
            btnRun.TabIndex = 2;
            btnRun.Text = "Run Fleet Routines";
            btnRun.UseVisualStyleBackColor = false;
            btnRun.Click += btnRun_Click;
            // 
            // rtbLog
            // 
            rtbLog.Anchor = AnchorStyles.None;
            rtbLog.Location = new Point(101, 191);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new Size(482, 154);
            rtbLog.TabIndex = 3;
            rtbLog.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(686, 450);
            Controls.Add(rtbLog);
            Controls.Add(btnRun);
            Controls.Add(btnInitialize);
            Controls.Add(ListBox1);
            Cursor = Cursors.HSplit;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox ListBox1;
        private Button btnInitialize;
        private Button btnRun;
        private RichTextBox rtbLog;
    }
}
