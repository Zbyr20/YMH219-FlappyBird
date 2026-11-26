namespace FlappyBird
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.topBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.chkSound = new System.Windows.Forms.CheckBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblHighScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.gamePanel = new FlappyBird.GamePanel();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.topBar.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // topBar
            //
            this.topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.topBar.Controls.Add(this.btnNewGame);
            this.topBar.Controls.Add(this.btnPause);
            this.topBar.Controls.Add(this.chkSound);
            this.topBar.Controls.Add(this.lblScore);
            this.topBar.Controls.Add(this.lblHighScore);
            this.topBar.Controls.Add(this.lblLevel);
            this.topBar.Controls.Add(this.lblSpeed);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Padding = new System.Windows.Forms.Padding(4);
            this.topBar.Size = new System.Drawing.Size(484, 66);
            this.topBar.TabIndex = 0;
            //
            // btnNewGame
            //
            this.btnNewGame.Location = new System.Drawing.Point(7, 7);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(110, 26);
            this.btnNewGame.TabIndex = 0;
            this.btnNewGame.TabStop = false;
            this.btnNewGame.Text = "Yeni Oyun (R)";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.BtnNewGame_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(123, 7);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(110, 26);
            this.btnPause.TabIndex = 1;
            this.btnPause.TabStop = false;
            this.btnPause.Text = "Duraklat (P)";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);
            //
            // chkSound
            //
            this.chkSound.AutoSize = true;
            this.chkSound.Checked = true;
            this.chkSound.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSound.ForeColor = System.Drawing.Color.White;
            this.chkSound.Location = new System.Drawing.Point(239, 10);
            this.chkSound.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.chkSound.Name = "chkSound";
            this.chkSound.Size = new System.Drawing.Size(48, 19);
            this.chkSound.TabIndex = 2;
            this.chkSound.TabStop = false;
            this.chkSound.Text = "Ses";
            this.chkSound.UseVisualStyleBackColor = true;
            //
            // lblScore
            //
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.Gold;
            this.lblScore.Location = new System.Drawing.Point(7, 40);
            this.lblScore.Margin = new System.Windows.Forms.Padding(3, 4, 12, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(60, 19);
            this.lblScore.TabIndex = 3;
            this.lblScore.Text = "Skor: 0";
            //
            // lblHighScore
            //
            this.lblHighScore.AutoSize = true;
            this.lblHighScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHighScore.ForeColor = System.Drawing.Color.LightGreen;
            this.lblHighScore.Location = new System.Drawing.Point(82, 40);
            this.lblHighScore.Margin = new System.Windows.Forms.Padding(3, 4, 12, 0);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Size = new System.Drawing.Size(70, 19);
            this.lblHighScore.TabIndex = 4;
            this.lblHighScore.Text = "Rekor: 0";
            //
            // lblLevel
            //
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblLevel.Location = new System.Drawing.Point(167, 40);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(3, 4, 12, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(70, 19);
            this.lblLevel.TabIndex = 5;
            this.lblLevel.Text = "Seviye: 1";
            //
            // lblSpeed
            //
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSpeed.ForeColor = System.Drawing.Color.Plum;
            this.lblSpeed.Location = new System.Drawing.Point(252, 40);
            this.lblSpeed.Margin = new System.Windows.Forms.Padding(3, 4, 12, 0);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(60, 19);
            this.lblSpeed.TabIndex = 6;
            this.lblSpeed.Text = "Hız: 3.0";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblInfo});
            this.statusStrip.Location = new System.Drawing.Point(0, 689);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(484, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            //
            // lblInfo
            //
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(80, 17);
            this.lblInfo.Text = "Durum: Hazır";
            //
            // gamePanel
            //
            this.gamePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamePanel.Location = new System.Drawing.Point(0, 66);
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Size = new System.Drawing.Size(484, 623);
            this.gamePanel.TabIndex = 1;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);
            this.gamePanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.GamePanel_MouseDown);
            this.gamePanel.Resize += new System.EventHandler(this.GamePanel_Resize);
            //
            // gameTimer
            //
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 711);
            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.topBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Flappy Bird";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel topBar;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.CheckBox chkSound;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblInfo;
        private GamePanel gamePanel;
        private System.Windows.Forms.Timer gameTimer;
    }
}
