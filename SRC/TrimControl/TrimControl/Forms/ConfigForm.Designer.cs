namespace TrimControl.Forms
{
    partial class ConfigForm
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
            this.btnSystem = new System.Windows.Forms.Button();
            this.btnUser = new System.Windows.Forms.Button();
            this.btnMotion = new System.Windows.Forms.Button();
            this.btnDriver = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelChild
            // 
            this.panelChild.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelChild.Location = new System.Drawing.Point(5, 46);
            this.panelChild.Name = "panelChild";
            this.panelChild.Size = new System.Drawing.Size(1890, 836);
            this.panelChild.TabIndex = 144;
            // 
            // btnSystem
            // 
            this.btnSystem.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSystem.Location = new System.Drawing.Point(5, 3);
            this.btnSystem.Name = "btnSystem";
            this.btnSystem.Size = new System.Drawing.Size(220, 40);
            this.btnSystem.TabIndex = 145;
            this.btnSystem.Text = "System";
            this.btnSystem.UseVisualStyleBackColor = false;
            this.btnSystem.Click += new System.EventHandler(this.btnSystem_Click);
            // 
            // btnUser
            // 
            this.btnUser.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUser.Location = new System.Drawing.Point(231, 3);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(220, 40);
            this.btnUser.TabIndex = 146;
            this.btnUser.Text = "User";
            this.btnUser.UseVisualStyleBackColor = false;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // btnMotion
            // 
            this.btnMotion.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMotion.Location = new System.Drawing.Point(457, 3);
            this.btnMotion.Name = "btnMotion";
            this.btnMotion.Size = new System.Drawing.Size(220, 40);
            this.btnMotion.TabIndex = 147;
            this.btnMotion.Text = "Motion";
            this.btnMotion.UseVisualStyleBackColor = false;
            this.btnMotion.Click += new System.EventHandler(this.btnMotion_Click);
            // 
            // btnDriver
            // 
            this.btnDriver.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDriver.Location = new System.Drawing.Point(683, 3);
            this.btnDriver.Name = "btnDriver";
            this.btnDriver.Size = new System.Drawing.Size(220, 40);
            this.btnDriver.TabIndex = 148;
            this.btnDriver.Text = "Driver";
            this.btnDriver.UseVisualStyleBackColor = false;
            this.btnDriver.Click += new System.EventHandler(this.btnDriver_Click);
            // 
            // ConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1900, 885);
            this.Controls.Add(this.btnDriver);
            this.Controls.Add(this.btnMotion);
            this.Controls.Add(this.btnUser);
            this.Controls.Add(this.btnSystem);
            this.Controls.Add(this.panelChild);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ConfigForm";
            this.Text = "ConfigForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelChild;
        private System.Windows.Forms.Button btnSystem;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Button btnMotion;
        private System.Windows.Forms.Button btnDriver;
    }
}