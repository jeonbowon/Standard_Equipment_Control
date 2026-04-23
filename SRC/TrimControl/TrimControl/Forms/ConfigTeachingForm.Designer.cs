namespace TrimControl.Forms
{
    partial class ConfigTeachingForm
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
            this.label8 = new System.Windows.Forms.Label();
            this.lblLdPicker_StandbyPos = new System.Windows.Forms.Label();
            this.txtLdPicker_StandbyPos = new System.Windows.Forms.TextBox();
            this.lblLdPicker_InletPos = new System.Windows.Forms.Label();
            this.txtLdPicker_InletPos = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSaveLoadPicker = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.txtLdPicker_StagePos = new System.Windows.Forms.TextBox();
            this.lblLdPicker_StagePos = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Navy;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(12, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(372, 39);
            this.label8.TabIndex = 180;
            this.label8.Text = "Unit Load Picker";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLdPicker_StandbyPos
            // 
            this.lblLdPicker_StandbyPos.BackColor = System.Drawing.Color.Gray;
            this.lblLdPicker_StandbyPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLdPicker_StandbyPos.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLdPicker_StandbyPos.ForeColor = System.Drawing.Color.White;
            this.lblLdPicker_StandbyPos.Location = new System.Drawing.Point(165, 45);
            this.lblLdPicker_StandbyPos.Name = "lblLdPicker_StandbyPos";
            this.lblLdPicker_StandbyPos.Size = new System.Drawing.Size(196, 32);
            this.lblLdPicker_StandbyPos.TabIndex = 299;
            this.lblLdPicker_StandbyPos.Text = "Standby Position";
            this.lblLdPicker_StandbyPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLdPicker_StandbyPos
            // 
            this.txtLdPicker_StandbyPos.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLdPicker_StandbyPos.Location = new System.Drawing.Point(8, 47);
            this.txtLdPicker_StandbyPos.Name = "txtLdPicker_StandbyPos";
            this.txtLdPicker_StandbyPos.Size = new System.Drawing.Size(151, 30);
            this.txtLdPicker_StandbyPos.TabIndex = 298;
            this.txtLdPicker_StandbyPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblLdPicker_InletPos
            // 
            this.lblLdPicker_InletPos.BackColor = System.Drawing.Color.Gray;
            this.lblLdPicker_InletPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLdPicker_InletPos.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLdPicker_InletPos.ForeColor = System.Drawing.Color.White;
            this.lblLdPicker_InletPos.Location = new System.Drawing.Point(165, 87);
            this.lblLdPicker_InletPos.Name = "lblLdPicker_InletPos";
            this.lblLdPicker_InletPos.Size = new System.Drawing.Size(196, 32);
            this.lblLdPicker_InletPos.TabIndex = 297;
            this.lblLdPicker_InletPos.Text = "Inlet Position";
            this.lblLdPicker_InletPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLdPicker_InletPos
            // 
            this.txtLdPicker_InletPos.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLdPicker_InletPos.Location = new System.Drawing.Point(8, 87);
            this.txtLdPicker_InletPos.Name = "txtLdPicker_InletPos";
            this.txtLdPicker_InletPos.Size = new System.Drawing.Size(151, 30);
            this.txtLdPicker_InletPos.TabIndex = 296;
            this.txtLdPicker_InletPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtLdPicker_StagePos);
            this.panel1.Controls.Add(this.lblLdPicker_StagePos);
            this.panel1.Controls.Add(this.txtLdPicker_InletPos);
            this.panel1.Controls.Add(this.btnSaveLoadPicker);
            this.panel1.Controls.Add(this.lblLdPicker_StandbyPos);
            this.panel1.Controls.Add(this.lblLdPicker_InletPos);
            this.panel1.Controls.Add(this.txtLdPicker_StandbyPos);
            this.panel1.Location = new System.Drawing.Point(12, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(372, 344);
            this.panel1.TabIndex = 300;
            // 
            // btnSaveLoadPicker
            // 
            this.btnSaveLoadPicker.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveLoadPicker.Image = global::TrimControl.Properties.Resources.Save;
            this.btnSaveLoadPicker.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaveLoadPicker.Location = new System.Drawing.Point(165, 270);
            this.btnSaveLoadPicker.Name = "btnSaveLoadPicker";
            this.btnSaveLoadPicker.Size = new System.Drawing.Size(196, 42);
            this.btnSaveLoadPicker.TabIndex = 301;
            this.btnSaveLoadPicker.Text = "Save";
            this.btnSaveLoadPicker.UseVisualStyleBackColor = true;
            this.btnSaveLoadPicker.Click += new System.EventHandler(this.btnSaveLoadPicker_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUndo.Image = global::TrimControl.Properties.Resources.Undo;
            this.btnUndo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUndo.Location = new System.Drawing.Point(473, 782);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(196, 42);
            this.btnUndo.TabIndex = 302;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // txtLdPicker_StagePos
            // 
            this.txtLdPicker_StagePos.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLdPicker_StagePos.Location = new System.Drawing.Point(8, 130);
            this.txtLdPicker_StagePos.Name = "txtLdPicker_StagePos";
            this.txtLdPicker_StagePos.Size = new System.Drawing.Size(151, 30);
            this.txtLdPicker_StagePos.TabIndex = 302;
            this.txtLdPicker_StagePos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblLdPicker_StagePos
            // 
            this.lblLdPicker_StagePos.BackColor = System.Drawing.Color.Gray;
            this.lblLdPicker_StagePos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLdPicker_StagePos.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLdPicker_StagePos.ForeColor = System.Drawing.Color.White;
            this.lblLdPicker_StagePos.Location = new System.Drawing.Point(165, 130);
            this.lblLdPicker_StagePos.Name = "lblLdPicker_StagePos";
            this.lblLdPicker_StagePos.Size = new System.Drawing.Size(196, 32);
            this.lblLdPicker_StagePos.TabIndex = 303;
            this.lblLdPicker_StagePos.Text = "Stage Position";
            this.lblLdPicker_StagePos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ConfigTeachingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1890, 836);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ConfigTeachingForm";
            this.Text = "ConfigTeachingForm";
            this.Shown += new System.EventHandler(this.ConfigTeachingForm_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblLdPicker_StandbyPos;
        private System.Windows.Forms.TextBox txtLdPicker_StandbyPos;
        private System.Windows.Forms.Label lblLdPicker_InletPos;
        private System.Windows.Forms.TextBox txtLdPicker_InletPos;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSaveLoadPicker;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.TextBox txtLdPicker_StagePos;
        private System.Windows.Forms.Label lblLdPicker_StagePos;
    }
}