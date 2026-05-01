using FirmwareTools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VCP_Test
{
    public partial class Form1 : Form
    {
        byte[] command_Bytes = new byte[8];
        int com_Counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            if (button_Start.Text == "Start")
            {
                button_Start.Text = "Stop";
                //timer1.Start();
            }
            else
            {
                button_Start.Text = "Start";
                //timer1.Stop();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            command_Bytes[0] = 0x00;
            command_Bytes[1] = 0x00;
            command_Bytes[2] = 0x00;
            command_Bytes[3] = 0x00;
            command_Bytes[4] = 0x00;
            command_Bytes[5] = 0x00;
            command_Bytes[6] = 0x00;
            command_Bytes[7] = Calculate_CheckSum(command_Bytes);

            vcp.Send_Data(command_Bytes);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Initialize_Virtual_COM_Port();
        }

        private void Initialize_Virtual_COM_Port()
        {

            vcp.Is_Minimised = true;
            vcp.Rx_Byte_Count = 8;
            vcp.Baud_Rate = 9600;
            vcp.Received_Data_Ready += Vcp_Received_Data_Ready;
            vcp.Start_Connection();

        }

        private void Vcp_Received_Data_Ready(object sender, EventArgs e)
        {
            var buf = vcp.Rx_Bytes;

            Show_Received_Bytes(buf);
            
        }

        private void Show_Received_Bytes(byte[] bytesToShow)
        {
            string s = "";

            for (int i = 0; i < bytesToShow.Length; i++)
            {
                s += Convert_To_Hex_Format(bytesToShow[i]) + ", ";
            }

            textBox_Rx_Bytes.Text = s;

        }

        private string Convert_To_Hex_Format(int n)
        {
            string s;
            s = Convert.ToString(n, 16);
            if (s.Length < 2)
            {
                s = "0" + s;
            }
            s = "0x" + s.ToUpper();
            return s;
        }


        private byte Calculate_CheckSum(byte[] data_Bytes)
        {
            int cs = 0;
            for (int i = 0; i < data_Bytes.Length - 1; i++)
            {
                cs = cs + data_Bytes[i];
            }
            return (byte)cs;
        }

        private void button_Bootloader_Click(object sender, EventArgs e)
        {
            command_Bytes[0] = 0x04;
            command_Bytes[1] = 0x00;
            command_Bytes[2] = 0x00;
            command_Bytes[3] = 0x00;
            command_Bytes[4] = 0x00;
            command_Bytes[5] = 0x00;
            command_Bytes[6] = 0x00;
            command_Bytes[7] = Calculate_CheckSum(command_Bytes);

            vcp.Send_Data(command_Bytes);


            //vcp.Stop_VCP();
            Thread.Sleep(500);                  // wait for USB re‑enumeration
        }

        private async void button_Uploader_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Filter = "Firmware files (*.bin;*.hex)|*.bin;*.hex|Binary files (*.bin)|*.bin|Intel HEX files (*.hex)|*.hex|All files (*.*)|*.*"; ;
                fileDialog.Title = "Select firmware BIN/HEX file";

                if (fileDialog.ShowDialog() != DialogResult.OK)
                    return;

                string file_path = fileDialog.FileName;

                progressBar_Upload.Minimum = 0;
                progressBar_Upload.Maximum = 100;
                progressBar_Upload.Value = 0;

                label_percent.Text = "0%";
                label_xmodem.Text = "Starting upload...";

                button_Uploader.Enabled = false;

                var uploader = new XModemUploader(vcp.SerialPort);

                uploader.ProgressChanged += (s, ev) =>
                {
                    int percent = (int)Math.Round(ev.Percent);

                    if (percent < 0) percent = 0;
                    if (percent > 100) percent = 100;

                    BeginInvoke(new Action(() =>
                    {
                        progressBar_Upload.Value = percent;
                        label_percent.Text = $"{ev.Percent:F1}%";
                        label_xmodem.Text = $"{ev.BytesSent}/{ev.TotalBytes} bytes";
                    }));
                };

                try
                {
                    /*
                     IMPORTANT:
                     Disable your normal serial receive parser here.
                     Otherwise it may consume XMODEM ACK/NAK/C bytes.

                     Example:
                     vcp.Received_Data_Ready -= Vcp_Received_Data_Ready;
                     or
                     vcp.SerialPort.DataReceived -= SerialPort_DataReceived;
                    */

                    var result = await uploader.UploadAsync(
                        file_path,
                        new XModemOptions
                        {
                            PacketSize = 1024,
                            ChecksumMode = XModemChecksumMode.ReceiverRequested,
                            InitialHandshakeTimeoutMs = 60000,
                            PacketResponseTimeoutMs = 10000,
                            MaxRetries = 30
                        });

                    progressBar_Upload.Value = 100;
                    label_percent.Text = "100%";
                    label_xmodem.Text = $"Done: {result.BytesSent} bytes, {result.PacketsSent} packets, Format: {result.FirmwareFormat}";

                    if (result.HasImageBaseAddress)
                    {
                        label_xmodem.Text += $", Base: 0x{result.ImageBaseAddress:X8}";
                    }
                }
                catch (Exception ex)
                {
                    label_xmodem.Text = "Upload failed.";
                    MessageBox.Show(
                        ex.Message,
                        "XMODEM Upload Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    /*
                     Re-enable your normal serial receive parser here.

                     Example:
                     vcp.Received_Data_Ready += Vcp_Received_Data_Ready;
                     or
                     vcp.SerialPort.DataReceived += SerialPort_DataReceived;
                    */

                    button_Uploader.Enabled = true;
                }
            }
        }
    }
}
