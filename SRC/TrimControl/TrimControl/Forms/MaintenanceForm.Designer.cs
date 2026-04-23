namespace TrimControl.Forms
{
    partial class MaintenanceForm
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
            this.panelChild = new System.Windows.Forms.Panel();
            this.btnHeater = new System.Windows.Forms.Button();
            this.btnVision = new System.Windows.Forms.Button();
            this.btnAxis = new System.Windows.Forms.Button();
            this.btnDIO = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelChild
            // 
            this.panelChild.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelChild.Location = new System.Drawing.Point(5, 46);
            this.panelChild.Name = "panelChild";
            this.panelChild.Size = new System.Drawing.Size(1890, 836);
            this.panelChild.TabIndex = 139;
            // 
            // btnHeater
            // 
            this.btnHeater.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHeater.Location = new System.Drawing.Point(683, 3);
            this.btnHeater.Name = "btnHeater";
            this.btnHeater.Size = new System.Drawing.Size(220, 40);
            this.btnHeater.TabIndex = 152;
            this.btnHeater.Text = "Heater";
            this.btnHeater.UseVisualStyleBackColor = false;
            // 
            // btnVision
            // 
            this.btnVision.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVision.Location = new System.Drawing.Point(457, 3);
            this.btnVision.Name = "btnVision";
            this.btnVision.Size = new System.Drawing.Size(220, 40);
            this.btnVision.TabIndex = 151;
            this.btnVision.Text = "Vision";
            this.btnVision.UseVisualStyleBackColor = false;
            // 
            // btnAxis
            // 
            this.btnAxis.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAxis.Location = new System.Drawing.Point(231, 3);
            this.btnAxis.Name = "btnAxis";
            this.btnAxis.Size = new System.Drawing.Size(220, 40);
            this.btnAxis.TabIndex = 150;
            this.btnAxis.Text = "Axis";
            this.btnAxis.UseVisualStyleBackColor = false;
            this.btnAxis.Click += new System.EventHandler(this.btnAxis_Click);
            // 
            // btnDIO
            // 
            this.btnDIO.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDIO.Location = new System.Drawing.Point(5, 3);
            this.btnDIO.Name = "btnDIO";
            this.btnDIO.Size = new System.Drawing.Size(220, 40);
            this.btnDIO.TabIndex = 149;
            this.btnDIO.Text = "DIO";
            this.btnDIO.UseVisualStyleBackColor = false;
            this.btnDIO.Click += new System.EventHandler(this.btnDIO_Click);
            // 
            // MaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1900, 885);
            this.Controls.Add(this.btnHeater);
            this.Controls.Add(this.panelChild);
            this.Controls.Add(this.btnVision);
            this.Controls.Add(this.btnDIO);
            this.Controls.Add(this.btnAxis);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MaintenanceForm";
            this.Text = "MaintenanceForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelChild;
        private System.Windows.Forms.Button btnHeater;
        private System.Windows.Forms.Button btnVision;
        private System.Windows.Forms.Button btnAxis;
        private System.Windows.Forms.Button btnDIO;
    }
}