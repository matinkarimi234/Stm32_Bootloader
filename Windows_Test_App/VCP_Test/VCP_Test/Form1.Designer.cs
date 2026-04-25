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
            this.SuspendLayout();
            // 
            // button_Start
            // 
            this.button_Start.Location = new System.Drawing.Point(161, 12);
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
            this.textBox_Rx_Bytes.Size = new System.Drawing.Size(384, 124);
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
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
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
    }
}

