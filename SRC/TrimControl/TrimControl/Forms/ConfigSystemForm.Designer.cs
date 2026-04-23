namespace TrimControl.Forms
{
    partial class ConfigSystemForm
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
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtLogPeriods = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnUseVac = new System.Windows.Forms.Button();
            this.checkBox_UseHoleVac = new System.Windows.Forms.CheckBox();
            this.checkBox_UsePadVac = new System.Windows.Forms.CheckBox();
            this.checkBox_UseLargeVac = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Navy;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(12, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(500, 30);
            this.label7.TabIndex = 192;
            this.label7.Text = "Log";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtLogPeriods);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 42);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(500, 88);
            this.panel1.TabIndex = 191;
            // 
            // txtLogPeriods
            // 
            this.txtLogPeriods.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogPeriods.Location = new System.Drawing.Point(212, 29);
            this.txtLogPeriods.Name = "txtLogPeriods";
            this.txtLogPeriods.Size = new System.Drawing.Size(224, 30);
            this.txtLogPeriods.TabIndex = 191;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Gray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 39);
            this.label1.TabIndex = 190;
            this.label1.Text = "Delete Periods(Days)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnUndo);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Location = new System.Drawing.Point(617, 704);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(556, 82);
            this.panel2.TabIndex = 194;
            // 
            // btnUndo
            // 
            this.btnUndo.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUndo.Image = global::TrimControl.Properties.Resources.Undo;
            this.btnUndo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUndo.Location = new System.Drawing.Point(288, 18);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(246, 42);
            this.btnUndo.TabIndex = 1;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::TrimControl.Properties.Resources.Save;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(16, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(246, 42);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Navy;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(617, 662);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(556, 39);
            this.label2.TabIndex = 193;
            this.label2.Text = "Axis List";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Navy;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(500, 30);
            this.label3.TabIndex = 195;
            this.label3.Text = "Ld Picker Vacuum";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.checkBox_UseLargeVac);
            this.panel3.Controls.Add(this.btnUseVac);
            this.panel3.Controls.Add(this.checkBox_UseHoleVac);
            this.panel3.Controls.Add(this.checkBox_UsePadVac);
            this.panel3.Location = new System.Drawing.Point(12, 166);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(500, 71);
            this.panel3.TabIndex = 196;
            // 
            // btnUseVac
            // 
            this.btnUseVac.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseVac.Image = global::TrimControl.Properties.Resources.Apply;
            this.btnUseVac.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUseVac.Location = new System.Drawing.Point(395, 15);
            this.btnUseVac.Name = "btnUseVac";
            this.btnUseVac.Size = new System.Drawing.Size(90, 40);
            this.btnUseVac.TabIndex = 232;
            this.btnUseVac.Text = "Apply";
            this.btnUseVac.UseVisualStyleBackColor = true;
            this.btnUseVac.Click += new System.EventHandler(this.btnUseVac_Click);
            // 
            // checkBox_UseHoleVac
            // 
            this.checkBox_UseHoleVac.AutoSize = true;
            this.checkBox_UseHoleVac.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_UseHoleVac.Location = new System.Drawing.Point(143, 24);
            this.checkBox_UseHoleVac.Name = "checkBox_UseHoleVac";
            this.checkBox_UseHoleVac.Size = new System.Drawing.Size(93, 22);
            this.checkBox_UseHoleVac.TabIndex = 231;
            this.checkBox_UseHoleVac.Text = "Use Hole";
            this.checkBox_UseHoleVac.UseVisualStyleBackColor = true;
            // 
            // checkBox_UsePadVac
            // 
            this.checkBox_UsePadVac.AutoSize = true;
            this.checkBox_UsePadVac.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_UsePadVac.Location = new System.Drawing.Point(35, 24);
            this.checkBox_UsePadVac.Name = "checkBox_UsePadVac";
            this.checkBox_UsePadVac.Size = new System.Drawing.Size(87, 22);
            this.checkBox_UsePadVac.TabIndex = 230;
            this.checkBox_UsePadVac.Text = "Use Pad";
            this.checkBox_UsePadVac.UseVisualStyleBackColor = true;
            // 
            // checkBox_UseLargeVac
            // 
            this.checkBox_UseLargeVac.AutoSize = true;
            this.checkBox_UseLargeVac.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_UseLargeVac.Location = new System.Drawing.Point(257, 24);
            this.checkBox_UseLargeVac.Name = "checkBox_UseLargeVac";
            this.checkBox_UseLargeVac.Size = new System.Drawing.Size(102, 22);
            this.checkBox_UseLargeVac.TabIndex = 233;
            this.checkBox_UseLargeVac.Text = "Use Large";
            this.checkBox_UseLargeVac.UseVisualStyleBackColor = true;
            // 
            // ConfigSystemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1890, 836);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ConfigSystemForm";
            this.Text = "ConfigSystemForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtLogPeriods;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.CheckBox checkBox_UsePadVac;
        private System.Windows.Forms.Button btnUseVac;
        private System.Windows.Forms.CheckBox checkBox_UseHoleVac;
        private System.Windows.Forms.CheckBox checkBox_UseLargeVac;
    }
}