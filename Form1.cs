using OxyPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace filtering_program
{
    
    public partial class Form1 : Form
    {


        private bool connection_toggle = false;
        private bool monitor_toggle = false;
        private bool record_toggle = false;
        
        //
        private PlotManager _plotManager;
        public Form1()
        {
            InitializeComponent();
           // LoadSerialPorts();
           LoadFilters();
            _plotManager = new PlotManager(SignalSpectrePlot);
        }

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_moving_average(double[] input, int size, int N, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_low_pass(double[] input, int size, double cutoff, double period, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_high_pass(double[] input, int size, double cutoff, double period, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_band_pass(double[] input, int size, double lowcut, double highcut, double period, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_median_filter(double[] input, int size, int N, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_lms_noise_reduction(double[] input, double[] noise, int size, double mu, int order, double[] output);

        [DllImport("filters.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void apply_fft_spectrum(double[] input, int size, double[] spectrum);

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoadFilters()
        {
            FilterSelect.Items.Clear();
            FilterSelect.Items.Add("No filter");
            FilterSelect.Items.Add("Moving Average");
            FilterSelect.Items.Add("Low Pass");
            FilterSelect.Items.Add("High Pass");
            FilterSelect.Items.Add("Band Pass");
            FilterSelect.Items.Add("Median");
            FilterSelect.Items.Add("LMS");
            //FilterSelect.Items.Add("FFT Spectrum");
            
            FilterSelect.SelectedIndex = 0; // selectează automat primul
        }


        private void ToggleConnect_Click(object sender, EventArgs e)
        {
            connection_toggle = !connection_toggle;

            if (connection_toggle)
            {
                //logica de conectare
                //tot aici se completeaza si progress_bar la if connected...
                //
                MonitorButton.Enabled = true;
                RecButton.Enabled = true;

                ConnectButton.Text = "DISCONNECT";
                ConnectButton.BackColor = Color.Crimson;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (!connection_toggle)
            {
                //Logica de salvare + mesaj
                MonitorButton.Enabled = false;
                RecButton.Enabled = false;

                ConnectButton.Text = "CONNECT";
                ConnectButton.BackColor = Color.Lime;

                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
                
        }
        private void ToggleMonitor_Click_1(object sender, EventArgs e)
        {
            monitor_toggle = !monitor_toggle;
            if (monitor_toggle)
            {
                MonitorButton.Text = "PAUSE";
                MonitorButton.BackColor = Color.LemonChiffon;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (!monitor_toggle)
            {
                MonitorButton.Text = "LISTEN";
                MonitorButton.BackColor = Color.SkyBlue;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
        }
        private void RecButton_Click(object sender, EventArgs e)
        {
            record_toggle = !record_toggle;

            if(record_toggle)
            {
                RecButton.Text = "STOP REC";
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (!record_toggle)
            {
                RecButton.Text = "REC";
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
        }


        private void FilterSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = FilterSelect.SelectedItem.ToString();

            // ascunde toate
            LowCutLabel.Visible = false;
            CutoffInput.Visible = false;
            HighCutInput.Visible = false;
            CutoffFrequencyLabel.Visible = false;
            HighCutLabel.Visible = false;
            FilterOrderLabel.Visible = false;
            FilterOrderInput.Visible = false;
            LearningFactorLabel.Visible = false;
            LearningFactorInput.Visible = false;

            // activează doar cele necesare
            if (selected == "Low Pass" || selected == "High Pass")
            {
                CutoffFrequencyLabel.Visible = true;
                CutoffInput.Visible = true;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (selected == "LMS")
            {
                FilterOrderLabel.Visible = true;
                FilterOrderInput.Visible = true;
                LearningFactorLabel.Visible = true;
                LearningFactorInput.Visible = true;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (selected == "Moving Average" || selected == "Median")
            {
                FilterOrderInput.Visible = true;
                FilterOrderLabel.Visible = true; // ca "N"
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
            else if (selected == "Band Pass")
            {
                LowCutLabel.Visible = true;
                CutoffInput.Visible = true;
                HighCutLabel.Visible = true;
                HighCutInput.Visible = true;
                InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
            }
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            InfoBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss:ff") + "] " + "\n");
        }


        private void InputLevel_Scroll(object sender, EventArgs e)
        {

        }
        //achizitia de semnal --> spectru _plotManager.UpdateSpectrum(spectrum);
    }
}
