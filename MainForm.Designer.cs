using System.Windows.Forms;
using System.Drawing;

namespace Ameise
{
    partial class MainForm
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
            this.drawingPanel = new Ameise.DoubleBufferedPanel();
            this.controlPanel = new Ameise.DoubleBufferedPanel();
            this.lblAddFood = new System.Windows.Forms.Label();
            this.lblXPos = new System.Windows.Forms.Label();
            this.numXPos = new System.Windows.Forms.NumericUpDown();
            this.lblYPos = new System.Windows.Forms.Label();
            this.numYPos = new System.Windows.Forms.NumericUpDown();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnLoadFood = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblFoodInNest = new System.Windows.Forms.Label();
            this.txtFoodInNest = new System.Windows.Forms.TextBox();
            this.lblTotalFoodCollected = new System.Windows.Forms.Label();
            this.txtTotalFoodCollected = new System.Windows.Forms.TextBox();
            this.lblStepsTaken = new System.Windows.Forms.Label();
            this.txtStepsTaken = new System.Windows.Forms.TextBox();
            this.lblAntSpeed = new System.Windows.Forms.Label();
            this.trackBarSpeed = new System.Windows.Forms.TrackBar();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnGoHome = new System.Windows.Forms.Button();
            this.btnSpawnRandomFood = new System.Windows.Forms.Button();
            this.controlPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numXPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).BeginInit();
            this.SuspendLayout();
            // 
            // drawingPanel
            // 
            this.drawingPanel.BackColor = System.Drawing.Color.LightGray;
            this.drawingPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.drawingPanel.Location = new System.Drawing.Point(12, 12);
            this.drawingPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.drawingPanel.Name = "drawingPanel";
            this.drawingPanel.Size = new System.Drawing.Size(513, 507);
            this.drawingPanel.TabIndex = 0;
            this.drawingPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawingPanel_Paint);
            // 
            // controlPanel
            // 
            this.controlPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.controlPanel.Controls.Add(this.lblAddFood);
            this.controlPanel.Controls.Add(this.lblXPos);
            this.controlPanel.Controls.Add(this.numXPos);
            this.controlPanel.Controls.Add(this.lblYPos);
            this.controlPanel.Controls.Add(this.numYPos);
            this.controlPanel.Controls.Add(this.lblAmount);
            this.controlPanel.Controls.Add(this.numAmount);
            this.controlPanel.Controls.Add(this.btnLoadFood);
            this.controlPanel.Controls.Add(this.lblStats);
            this.controlPanel.Controls.Add(this.lblFoodInNest);
            this.controlPanel.Controls.Add(this.txtFoodInNest);
            this.controlPanel.Controls.Add(this.lblTotalFoodCollected);
            this.controlPanel.Controls.Add(this.txtTotalFoodCollected);
            this.controlPanel.Controls.Add(this.lblStepsTaken);
            this.controlPanel.Controls.Add(this.txtStepsTaken);
            this.controlPanel.Controls.Add(this.lblAntSpeed);
            this.controlPanel.Controls.Add(this.trackBarSpeed);
            this.controlPanel.Location = new System.Drawing.Point(537, 12);
            this.controlPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(256, 507);
            this.controlPanel.TabIndex = 1;
            // 
            // lblAddFood
            // 
            this.lblAddFood.AutoSize = true;
            this.lblAddFood.Location = new System.Drawing.Point(12, 12);
            this.lblAddFood.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddFood.Name = "lblAddFood";
            this.lblAddFood.Size = new System.Drawing.Size(98, 15);
            this.lblAddFood.TabIndex = 0;
            this.lblAddFood.Text = "Add Food Source";
            // 
            // lblXPos
            // 
            this.lblXPos.AutoSize = true;
            this.lblXPos.Location = new System.Drawing.Point(12, 40);
            this.lblXPos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblXPos.Name = "lblXPos";
            this.lblXPos.Size = new System.Drawing.Size(41, 15);
            this.lblXPos.TabIndex = 1;
            this.lblXPos.Text = "X-Pos:";
            // 
            // numXPos
            // 
            this.numXPos.Location = new System.Drawing.Point(70, 38);
            this.numXPos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numXPos.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numXPos.Name = "numXPos";
            this.numXPos.Size = new System.Drawing.Size(58, 23);
            this.numXPos.TabIndex = 2;
            // 
            // lblYPos
            // 
            this.lblYPos.AutoSize = true;
            this.lblYPos.Location = new System.Drawing.Point(12, 73);
            this.lblYPos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblYPos.Name = "lblYPos";
            this.lblYPos.Size = new System.Drawing.Size(41, 15);
            this.lblYPos.TabIndex = 3;
            this.lblYPos.Text = "Y-Pos:";
            // 
            // numYPos
            // 
            this.numYPos.Location = new System.Drawing.Point(70, 70);
            this.numYPos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numYPos.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numYPos.Name = "numYPos";
            this.numYPos.Size = new System.Drawing.Size(58, 23);
            this.numYPos.TabIndex = 4;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(12, 105);
            this.lblAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(54, 15);
            this.lblAmount.TabIndex = 5;
            this.lblAmount.Text = "Amount:";
            // 
            // numAmount
            // 
            this.numAmount.Location = new System.Drawing.Point(70, 103);
            this.numAmount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numAmount.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numAmount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(82, 23);
            this.numAmount.TabIndex = 6;
            this.numAmount.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnLoadFood
            // 
            this.btnLoadFood.Location = new System.Drawing.Point(12, 137);
            this.btnLoadFood.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoadFood.Name = "btnLoadFood";
            this.btnLoadFood.Size = new System.Drawing.Size(117, 27);
            this.btnLoadFood.TabIndex = 7;
            this.btnLoadFood.Text = "Load Food";
            this.btnLoadFood.UseVisualStyleBackColor = true;
            this.btnLoadFood.Click += new System.EventHandler(this.btnLoadFood_Click);
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStats.Location = new System.Drawing.Point(12, 183);
            this.lblStats.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(36, 13);
            this.lblStats.TabIndex = 8;
            this.lblStats.Text = "Stats";
            // 
            // lblFoodInNest
            // 
            this.lblFoodInNest.AutoSize = true;
            this.lblFoodInNest.Location = new System.Drawing.Point(12, 212);
            this.lblFoodInNest.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFoodInNest.Name = "lblFoodInNest";
            this.lblFoodInNest.Size = new System.Drawing.Size(120, 15);
            this.lblFoodInNest.TabIndex = 9;
            this.lblFoodInNest.Text = "Current Food In Nest:";
            // 
            // txtFoodInNest
            // 
            this.txtFoodInNest.Location = new System.Drawing.Point(175, 209);
            this.txtFoodInNest.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtFoodInNest.Name = "txtFoodInNest";
            this.txtFoodInNest.ReadOnly = true;
            this.txtFoodInNest.Size = new System.Drawing.Size(58, 23);
            this.txtFoodInNest.TabIndex = 10;
            this.txtFoodInNest.Text = "0";
            // 
            // lblTotalFoodCollected
            // 
            this.lblTotalFoodCollected.AutoSize = true;
            this.lblTotalFoodCollected.Location = new System.Drawing.Point(12, 243);
            this.lblTotalFoodCollected.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalFoodCollected.Name = "lblTotalFoodCollected";
            this.lblTotalFoodCollected.Size = new System.Drawing.Size(90, 15);
            this.lblTotalFoodCollected.TabIndex = 11;
            this.lblTotalFoodCollected.Text = "Food Collected:";
            // 
            // txtTotalFoodCollected
            // 
            this.txtTotalFoodCollected.Location = new System.Drawing.Point(175, 240);
            this.txtTotalFoodCollected.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTotalFoodCollected.Name = "txtTotalFoodCollected";
            this.txtTotalFoodCollected.ReadOnly = true;
            this.txtTotalFoodCollected.Size = new System.Drawing.Size(58, 23);
            this.txtTotalFoodCollected.TabIndex = 12;
            this.txtTotalFoodCollected.Text = "0";
            // 
            // lblStepsTaken
            // 
            this.lblStepsTaken.AutoSize = true;
            this.lblStepsTaken.Location = new System.Drawing.Point(12, 275);
            this.lblStepsTaken.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStepsTaken.Name = "lblStepsTaken";
            this.lblStepsTaken.Size = new System.Drawing.Size(71, 15);
            this.lblStepsTaken.TabIndex = 13;
            this.lblStepsTaken.Text = "Steps Taken:";
            // 
            // txtStepsTaken
            // 
            this.txtStepsTaken.Location = new System.Drawing.Point(175, 271);
            this.txtStepsTaken.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtStepsTaken.Name = "txtStepsTaken";
            this.txtStepsTaken.ReadOnly = true;
            this.txtStepsTaken.Size = new System.Drawing.Size(58, 23);
            this.txtStepsTaken.TabIndex = 14;
            this.txtStepsTaken.Text = "0";
            // 
            // lblAntSpeed
            // 
            this.lblAntSpeed.AutoSize = true;
            this.lblAntSpeed.Location = new System.Drawing.Point(12, 306);
            this.lblAntSpeed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAntSpeed.Name = "lblAntSpeed";
            this.lblAntSpeed.Size = new System.Drawing.Size(91, 15);
            this.lblAntSpeed.TabIndex = 15;
            this.lblAntSpeed.Text = "Ant Speed (ms):";
            // 
            // trackBarSpeed
            // 
            this.trackBarSpeed.LargeChange = 100;
            this.trackBarSpeed.Location = new System.Drawing.Point(12, 329);
            this.trackBarSpeed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.trackBarSpeed.Maximum = 1000;
            this.trackBarSpeed.Minimum = 1;
            this.trackBarSpeed.Name = "trackBarSpeed";
            this.trackBarSpeed.Size = new System.Drawing.Size(233, 45);
            this.trackBarSpeed.SmallChange = 50;
            this.trackBarSpeed.TabIndex = 16;
            this.trackBarSpeed.TickFrequency = 100;
            this.trackBarSpeed.Value = 200;
            this.trackBarSpeed.ValueChanged += new System.EventHandler(this.trackBarSpeed_ValueChanged);
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(12, 531);
            this.btnRun.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(93, 27);
            this.btnRun.TabIndex = 2;
            this.btnRun.Text = "Run";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(117, 531);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(93, 27);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnGoHome
            // 
            this.btnGoHome.Location = new System.Drawing.Point(222, 531);
            this.btnGoHome.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnGoHome.Name = "btnGoHome";
            this.btnGoHome.Size = new System.Drawing.Size(93, 27);
            this.btnGoHome.TabIndex = 4;
            this.btnGoHome.Text = "Go Home";
            this.btnGoHome.UseVisualStyleBackColor = true;
            this.btnGoHome.Click += new System.EventHandler(this.btnGoHome_Click);
            // 
            // btnSpawnRandomFood
            // 
            this.btnSpawnRandomFood.Location = new System.Drawing.Point(327, 531);
            this.btnSpawnRandomFood.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSpawnRandomFood.Name = "btnSpawnRandomFood";
            this.btnSpawnRandomFood.Size = new System.Drawing.Size(110, 27);
            this.btnSpawnRandomFood.TabIndex = 5;
            this.btnSpawnRandomFood.Text = "Spawn Random";
            this.btnSpawnRandomFood.UseVisualStyleBackColor = true;
            this.btnSpawnRandomFood.Click += new System.EventHandler(this.btnSpawnRandomFood_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(810, 567);
            this.Controls.Add(this.btnSpawnRandomFood);
            this.Controls.Add(this.btnGoHome);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.controlPanel);
            this.Controls.Add(this.drawingPanel);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "MainForm";
            this.Text = "Ant Foraging Simulation";
            this.controlPanel.ResumeLayout(false);
            this.controlPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numXPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Label lblAddFood;
        private Label lblXPos;
        private NumericUpDown numXPos;
        private Label lblYPos;
        private NumericUpDown numYPos;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Button btnLoadFood;
        private Label lblStats;
        private Label lblFoodInNest;
        private TextBox txtFoodInNest;
        private Label lblTotalFoodCollected;
        private TextBox txtTotalFoodCollected;
        private Label lblStepsTaken;
        private TextBox txtStepsTaken;
        private Label lblAntSpeed;
        private TrackBar trackBarSpeed;
        private Button btnRun;
        private Button btnStop;
        private Button btnGoHome;
        private Button btnSpawnRandomFood;
        private DoubleBufferedPanel drawingPanel;
        private DoubleBufferedPanel controlPanel;
    }
}