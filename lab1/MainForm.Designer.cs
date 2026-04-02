using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace lab1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnStart, btnStop, btnX1, btnX10;

        private Button btnXin2Plus;
        private Button btnXin3Plus;

        private Button btnXin2Minus;
        private Button btnXin3Minus;

        private Timer timer1;
        private Label lblZ1;
        private Chart chart1;
        private PictureBox pictureBox1;
        private Label lblXin1;
        private Label lblXin2;
        private Label lblXin3;
        private Label lblXout;
        private Label lblSetpoint;
        private Button btnSPPlus;
        private Button btnSPMinus;
        private Button btnAuto;
        private Button btnManual;
        private Button btnStepSmall;
        private Button btnStepMedium;
        private Button btnStepLarge;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnX1 = new System.Windows.Forms.Button();
            this.btnX10 = new System.Windows.Forms.Button();
            this.btnXin2Plus = new System.Windows.Forms.Button();
            this.btnXin2Minus = new System.Windows.Forms.Button();
            this.btnXin3Plus = new System.Windows.Forms.Button();
            this.btnXin3Minus = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblZ1 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblXin1 = new System.Windows.Forms.Label();
            this.lblXin2 = new System.Windows.Forms.Label();
            this.lblXin3 = new System.Windows.Forms.Label();
            this.lblXout = new System.Windows.Forms.Label();
            this.btnSPPlus = new System.Windows.Forms.Button();
            this.btnSPMinus = new System.Windows.Forms.Button();
            this.lblSetpoint = new System.Windows.Forms.Label();
            this.btnAuto = new System.Windows.Forms.Button();
            this.btnManual = new System.Windows.Forms.Button();
            this.btnStepSmall = new System.Windows.Forms.Button();
            this.btnStepMedium = new System.Windows.Forms.Button();
            this.btnStepLarge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(20, 20);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(100, 20);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnX1
            // 
            this.btnX1.Location = new System.Drawing.Point(180, 20);
            this.btnX1.Name = "btnX1";
            this.btnX1.Size = new System.Drawing.Size(75, 23);
            this.btnX1.TabIndex = 2;
            this.btnX1.Text = "X1";
            this.btnX1.Click += new System.EventHandler(this.btnX1_Click);
            // 
            // btnX10
            // 
            this.btnX10.Location = new System.Drawing.Point(240, 20);
            this.btnX10.Name = "btnX10";
            this.btnX10.Size = new System.Drawing.Size(75, 23);
            this.btnX10.TabIndex = 3;
            this.btnX10.Text = "X10";
            this.btnX10.Click += new System.EventHandler(this.btnX10_Click);
            // 
            // btnXin2Plus
            // 
            this.btnXin2Plus.Location = new System.Drawing.Point(20, 90);
            this.btnXin2Plus.Name = "btnXin2Plus";
            this.btnXin2Plus.Size = new System.Drawing.Size(75, 23);
            this.btnXin2Plus.TabIndex = 5;
            this.btnXin2Plus.Text = "Xin2 +";
            this.btnXin2Plus.Click += new System.EventHandler(this.btnXin2Plus_Click);
            // 
            // btnXin2Minus
            // 
            this.btnXin2Minus.Location = new System.Drawing.Point(100, 90);
            this.btnXin2Minus.Name = "btnXin2Minus";
            this.btnXin2Minus.Size = new System.Drawing.Size(75, 23);
            this.btnXin2Minus.TabIndex = 6;
            this.btnXin2Minus.Text = "Xin2 -";
            this.btnXin2Minus.Click += new System.EventHandler(this.btnXin2Minus_Click);
            // 
            // btnXin3Plus
            // 
            this.btnXin3Plus.Location = new System.Drawing.Point(20, 120);
            this.btnXin3Plus.Name = "btnXin3Plus";
            this.btnXin3Plus.Size = new System.Drawing.Size(75, 23);
            this.btnXin3Plus.TabIndex = 8;
            this.btnXin3Plus.Text = "Xin3 +";
            this.btnXin3Plus.Click += new System.EventHandler(this.btnXin3Plus_Click);
            // 
            // btnXin3Minus
            // 
            this.btnXin3Minus.Location = new System.Drawing.Point(100, 120);
            this.btnXin3Minus.Name = "btnXin3Minus";
            this.btnXin3Minus.Size = new System.Drawing.Size(75, 23);
            this.btnXin3Minus.TabIndex = 9;
            this.btnXin3Minus.Text = "Xin3 -";
            this.btnXin3Minus.Click += new System.EventHandler(this.btnXin3Minus_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblZ1
            // 
            this.lblZ1.Location = new System.Drawing.Point(20, 220);
            this.lblZ1.Name = "lblZ1";
            this.lblZ1.Size = new System.Drawing.Size(100, 23);
            this.lblZ1.TabIndex = 14;
            this.lblZ1.Text = "Z1: 10.00";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(20, 250);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Z1";
            series2.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "SP";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Legend = "Legend1";
            series3.Name = "Xin2";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Xin3";
            this.chart1.Series.Add(series1);
            this.chart1.Series.Add(series2);
            this.chart1.Series.Add(series3);
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(500, 200);
            this.chart1.TabIndex = 15;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(550, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(238, 174);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // lblXin1
            // 
            this.lblXin1.Location = new System.Drawing.Point(200, 60);
            this.lblXin1.Name = "lblXin1";
            this.lblXin1.Size = new System.Drawing.Size(100, 23);
            this.lblXin1.TabIndex = 4;
            this.lblXin1.Text = "Xin1: 3";
            // 
            // lblXin2
            // 
            this.lblXin2.Location = new System.Drawing.Point(200, 90);
            this.lblXin2.Name = "lblXin2";
            this.lblXin2.Size = new System.Drawing.Size(100, 23);
            this.lblXin2.TabIndex = 7;
            this.lblXin2.Text = "Xin2: 0";
            // 
            // lblXin3
            // 
            this.lblXin3.Location = new System.Drawing.Point(200, 120);
            this.lblXin3.Name = "lblXin3";
            this.lblXin3.Size = new System.Drawing.Size(100, 23);
            this.lblXin3.TabIndex = 10;
            this.lblXin3.Text = "Xin3: 0";
            // 
            // lblXout
            // 
            this.lblXout.Location = new System.Drawing.Point(200, 150);
            this.lblXout.Name = "lblXout";
            this.lblXout.Size = new System.Drawing.Size(100, 23);
            this.lblXout.TabIndex = 11;
            this.lblXout.Text = "Xout: 15";
            // 
            // btnSPPlus
            // 
            this.btnSPPlus.Location = new System.Drawing.Point(20, 180);
            this.btnSPPlus.Name = "btnSPPlus";
            this.btnSPPlus.Size = new System.Drawing.Size(75, 23);
            this.btnSPPlus.TabIndex = 12;
            this.btnSPPlus.Text = "SP +";
            this.btnSPPlus.Click += new System.EventHandler(this.btnSPPlus_Click);
            // 
            // btnSPMinus
            // 
            this.btnSPMinus.Location = new System.Drawing.Point(100, 180);
            this.btnSPMinus.Name = "btnSPMinus";
            this.btnSPMinus.Size = new System.Drawing.Size(75, 23);
            this.btnSPMinus.TabIndex = 13;
            this.btnSPMinus.Text = "SP -";
            this.btnSPMinus.Click += new System.EventHandler(this.btnSPMinus_Click);
            // 
            // lblSetpoint
            // 
            this.lblSetpoint.Location = new System.Drawing.Point(200, 180);
            this.lblSetpoint.Name = "lblSetpoint";
            this.lblSetpoint.Size = new System.Drawing.Size(100, 23);
            this.lblSetpoint.TabIndex = 14;
            this.lblSetpoint.Text = "SP: 15";
            // 
            // btnAuto
            // 
            this.btnAuto.Location = new System.Drawing.Point(320, 60);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(75, 23);
            this.btnAuto.TabIndex = 15;
            this.btnAuto.Text = "Auto";
            this.btnAuto.Click += new System.EventHandler(this.btnAuto_Click);
            // 
            // btnManual
            // 
            this.btnManual.Location = new System.Drawing.Point(320, 90);
            this.btnManual.Name = "btnManual";
            this.btnManual.Size = new System.Drawing.Size(75, 23);
            this.btnManual.TabIndex = 16;
            this.btnManual.Text = "Manual";
            this.btnManual.Click += new System.EventHandler(this.btnManual_Click);
            // 
            // btnStepSmall
            // 
            this.btnStepSmall.Location = new System.Drawing.Point(320, 120);
            this.btnStepSmall.Name = "btnStepSmall";
            this.btnStepSmall.Size = new System.Drawing.Size(60, 23);
            this.btnStepSmall.TabIndex = 17;
            this.btnStepSmall.Text = "0.01";
            this.btnStepSmall.Click += new System.EventHandler(this.btnStepSmall_Click);
            // 
            // btnStepMedium
            // 
            this.btnStepMedium.Location = new System.Drawing.Point(390, 120);
            this.btnStepMedium.Name = "btnStepMedium";
            this.btnStepMedium.Size = new System.Drawing.Size(60, 23);
            this.btnStepMedium.TabIndex = 18;
            this.btnStepMedium.Text = "0.1";
            this.btnStepMedium.Click += new System.EventHandler(this.btnStepMedium_Click);
            // 
            // btnStepLarge
            // 
            this.btnStepLarge.Location = new System.Drawing.Point(460, 120);
            this.btnStepLarge.Name = "btnStepLarge";
            this.btnStepLarge.Size = new System.Drawing.Size(60, 23);
            this.btnStepLarge.TabIndex = 19;
            this.btnStepLarge.Text = "1";
            this.btnStepLarge.Click += new System.EventHandler(this.btnStepLarge_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnX1);
            this.Controls.Add(this.btnX10);
            this.Controls.Add(this.lblXin1);
            this.Controls.Add(this.btnXin2Plus);
            this.Controls.Add(this.btnXin2Minus);
            this.Controls.Add(this.lblXin2);
            this.Controls.Add(this.btnXin3Plus);
            this.Controls.Add(this.btnXin3Minus);
            this.Controls.Add(this.lblXin3);
            this.Controls.Add(this.lblXout);
            this.Controls.Add(this.btnSPPlus);
            this.Controls.Add(this.btnSPMinus);
            this.Controls.Add(this.lblSetpoint);
            this.Controls.Add(this.btnAuto);
            this.Controls.Add(this.btnManual);
            this.Controls.Add(this.btnStepSmall);
            this.Controls.Add(this.btnStepMedium);
            this.Controls.Add(this.btnStepLarge);
            this.Controls.Add(this.lblZ1);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "MainForm";
            this.Text = "lab1 - Tank Control";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }
    }
}