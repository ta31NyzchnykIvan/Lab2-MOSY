using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using lab1.Blocks;

namespace lab1
{
    public partial class MainForm : Form
    {
        double Z1 = 0;
        double Xin1 = 3, Xin2 = 0, Xin3 = 0, Xout = 15;
        double SetPoint = 15;
        double dt = 0.1;
        double speed = 1.0;
        Tank tankModel;
        PidBlock pid;

        bool autoMode = false;
        double manualOutput = 0.0;

        public MainForm()
        {
            InitializeComponent();
            tankModel = new Tank(dt, 1.0, 1.0, 1.0, 1.0, 1.0);
            lblXin1.Text = $"Xin1: {Xin1}";
            lblXout.Text = $"Xout: {Xout}";
            lblSetpoint.Text = $"SP: {SetPoint}";

            pid = new PidBlock(dt, 2.0, 0.5, 0.1, 0, 100);
            pid.Reset(tankModel.Y, Xin2);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void btnX1_Click(object sender, EventArgs e)
        {
            speed = 1.0;
        }

        private void btnX10_Click(object sender, EventArgs e)
        {
            speed = 10.0;
        }

        private void btnXin2Plus_Click(object sender, EventArgs e) 
        { 
            Xin2++; lblXin2.Text = $"Xin2: {Xin2}"; 
        }

        private void btnXin2Minus_Click(object sender, EventArgs e) 
        { 
            Xin2--; lblXin2.Text = $"Xin2: {Xin2}"; 
        }

        private void btnXin3Plus_Click(object sender, EventArgs e) 
        { 
            Xin3++; lblXin3.Text = $"Xin3: {Xin3}"; 
        }

        private void btnXin3Minus_Click(object sender, EventArgs e) 
        { 
            Xin3--; lblXin3.Text = $"Xin3: {Xin3}"; 
        }

        private void btnSPPlus_Click(object sender, EventArgs e)
        {
            SetPoint++; lblSetpoint.Text = $"SP: {SetPoint}";
        }

        private void btnSPMinus_Click(object sender, EventArgs e)
        {
            SetPoint--; lblSetpoint.Text = $"SP: {SetPoint}";
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            autoMode = true;
            pid.EnableAuto(SetPoint, Xin2, tankModel.Y);
        }

        private void btnManual_Click(object sender, EventArgs e)
        {
            autoMode = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int steps = Math.Max(1, (int)Math.Round(timer1.Interval / (dt * 1000.0) * speed));
            for (int i = 0; i < steps; i++)
            {
                tankModel.Xin1 = Xin1;
                tankModel.Xin2 = Xin2;
                tankModel.Xin3 = Xin3;

                if (autoMode)
                {
                    double pidOut = pid.Update(SetPoint, tankModel.Y);
                    Xin2 = pidOut;
                    lblXin2.Text = $"Xin2: {Xin2:F2}";
                }

                tankModel.Xout = Xout;
                tankModel.Calc();
            }

            Z1 = tankModel.Y;
            lblZ1.Text = $"Z1: {Z1:F2}";
            chart1.Series["Z1"].Points.AddY(Z1);
            if (chart1.Series.IndexOf("SP") >= 0) chart1.Series["SP"].Points.AddY(SetPoint);
            if (chart1.Series.IndexOf("Xin2") >= 0) chart1.Series["Xin2"].Points.AddY(Xin2);
            if (chart1.Series.IndexOf("Xin3") >= 0) chart1.Series["Xin3"].Points.AddY(Xin3);
            chart1.Legends[0].Enabled = true;
            lblXout.Text = $"Xout: {Xout:F2}";
        }
    }
}