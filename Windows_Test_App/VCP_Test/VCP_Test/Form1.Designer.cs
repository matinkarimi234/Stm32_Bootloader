namespace VCP_Test
{
    partial class Form1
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
            this.button_Start = new System.Windows.Forms.Button();
            this.textBox_Rx_Bytes = new System.Windows.Forms.TextBox();
            this.vcp = new Simple_VCP_Control.Simple_VCP_Control();
            this.button_Bootloader = new System.Windows.Forms.Button();
            this.button_Uploader = new System.Windows.Forms.Button();
            this.label_xmodem = new System.Windows.Forms.Label();
            this.progressBar_Upload = new System.Windows.Forms.ProgressBar();
            this.label_percent = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_Start
            // 
            this.button_Start.Location = new System.Drawing.Point(194, 12);
            this.button_Start.Name = "button_Start";
            this.button_Start.Size = new System.Drawing.Size(75, 23);
            this.button_Start.TabIndex = 1;
            this.button_Start.Text = "Start";
            this.button_Start.UseVisualStyleBackColor = true;
            this.button_Start.Click += new System.EventHandler(this.button_Start_Click);
            // 
            // textBox_Rx_Bytes
            // 
            this.textBox_Rx_Bytes.Location = new System.Drawing.Point(12, 255);
            this.textBox_Rx_Bytes.Multiline = true;
            this.textBox_Rx_Bytes.Name = "textBox_Rx_Bytes";
            this.textBox_Rx_Bytes.Size = new System.Drawing.Size(257, 124);
            this.textBox_Rx_Bytes.TabIndex = 2;
            // 
            // vcp
            // 
            this.vcp.Baud_Rate = 9600;
            this.vcp.Is_Minimised = false;
            this.vcp.Location = new System.Drawing.Point(12, 12);
            this.vcp.Name = "vcp";
            this.vcp.Rx_Byte_Count = 8;
            this.vcp.Rx_Bytes = new byte[] {
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0)),
        ((byte)(0))};
            this.vcp.Size = new System.Drawing.Size(128, 28);
            this.vcp.TabIndex = 3;
            // 
            // button_Bootloader
            // 
            this.button_Bootloader.Location = new System.Drawing.Point(12, 153);
            this.button_Bootloader.Name = "button_Bootloader";
            this.button_Bootloader.Size = new System.Drawing.Size(75, 23);
            this.button_Bootloader.TabIndex = 4;
            this.button_Bootloader.Text = "Bootloader";
            this.button_Bootloader.UseVisualStyleBackColor = true;
            this.button_Bootloader.Click += new System.EventHandler(this.button_Bootloader_Click);
            // 
            // button_Uploader
            // 
            this.button_Uploader.Location = new System.Drawing.Point(194, 153);
            this.button_Uploader.Name = "button_Uploader";
            this.button_Uploader.Size = new System.Drawing.Size(75, 23);
            this.button_Uploader.TabIndex = 5;
            this.button_Uploader.Text = "Upload";
            this.button_Uploader.UseVisualStyleBackColor = true;
            this.button_Uploader.Click += new System.EventHandler(this.button_Uploader_Click);
            // 
            // label_xmodem
            // 
            this.label_xmodem.AutoSize = true;
            this.label_xmodem.Location = new System.Drawing.Point(120, 193);
            this.label_xmodem.Name = "label_xmodem";
            this.label_xmodem.Size = new System.Drawing.Size(37, 13);
            this.label_xmodem.TabIndex = 6;
            this.label_xmodem.Text = "Status";
            // 
            // progressBar_Upload
            // 
            this.progressBar_Upload.ForeColor = System.Drawing.Color.LimeGreen;
            this.progressBar_Upload.Location = new System.Drawing.Point(12, 224);
            this.progressBar_Upload.Name = "progressBar_Upload";
            this.progressBar_Upload.Size = new System.Drawing.Size(257, 25);
            this.progressBar_Upload.Step = 1;
            this.progressBar_Upload.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar_Upload.TabIndex = 7;
            // 
            // label_percent
            // 
            this.label_percent.AutoSize = true;
            this.label_percent.BackColor = System.Drawing.Color.Transparent;
            this.label_percent.Location = new System.Drawing.Point(236, 208);
            this.label_percent.Name = "label_percent";
            this.label_percent.Size = new System.Drawing.Size(21, 13);
            this.label_percent.TabIndex = 8;
            this.label_percent.Text = "0%";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 397);
            this.Controls.Add(this.label_percent);
            this.Controls.Add(this.progressBar_Upload);
            this.Controls.Add(this.label_xmodem);
            this.Controls.Add(this.button_Uploader);
            this.Controls.Add(this.button_Bootloader);
            this.Controls.Add(this.vcp);
            this.Controls.Add(this.textBox_Rx_Bytes);
            this.Controls.Add(this.button_Start);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_Start;
        private System.Windows.Forms.TextBox textBox_Rx_Bytes;
        private Simple_VCP_Control.Simple_VCP_Control vcp;
        private System.Windows.Forms.Button button_Bootloader;
        private System.Windows.Forms.Button button_Uploader;
        private System.Windows.Forms.Label label_xmodem;
        private System.Windows.Forms.ProgressBar progressBar_Upload;
        private System.Windows.Forms.Label label_percent;
    }
}

