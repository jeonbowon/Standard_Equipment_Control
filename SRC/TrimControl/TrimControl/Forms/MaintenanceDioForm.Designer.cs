namespace TrimControl.Forms
{
    partial class MaintenanceDioForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaintenanceDioForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblInputPageIndex = new System.Windows.Forms.Label();
            this.buttonInputFirst = new System.Windows.Forms.Button();
            this.buttonInputLast = new System.Windows.Forms.Button();
            this.buttonInputNext = new System.Windows.Forms.Button();
            this.buttonInputPrev = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblOutputPageIndex = new System.Windows.Forms.Label();
            this.buttonOutputLast = new System.Windows.Forms.Button();
            this.buttonOutputFirst = new System.Windows.Forms.Button();
            this.buttonOutputNext = new System.Windows.Forms.Button();
            this.buttonOutputPrev = new System.Windows.Forms.Button();
            this.InputContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridInput = new System.Windows.Forms.DataGridView();
            this.InputStatus = new System.Windows.Forms.DataGridViewImageColumn();
            this.InputIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InputLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InputName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OutputStatus = new System.Windows.Forms.DataGridViewImageColumn();
            this.OutputIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OutputLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OutputName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OutputContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timerUIUpdate = new System.Windows.Forms.Timer(this.components);
            this.gridOutput = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOutput)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblInputPageIndex);
            this.panel1.Controls.Add(this.buttonInputFirst);
            this.panel1.Controls.Add(this.buttonInputLast);
            this.panel1.Controls.Add(this.buttonInputNext);
            this.panel1.Controls.Add(this.buttonInputPrev);
            this.panel1.Location = new System.Drawing.Point(281, 794);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(603, 40);
            this.panel1.TabIndex = 136;
            // 
            // lblInputPageIndex
            // 
            this.lblInputPageIndex.AutoSize = true;
            this.lblInputPageIndex.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInputPageIndex.Location = new System.Drawing.Point(284, 10);
            this.lblInputPageIndex.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInputPageIndex.Name = "lblInputPageIndex";
            this.lblInputPageIndex.Size = new System.Drawing.Size(32, 16);
            this.lblInputPageIndex.TabIndex = 108;
            this.lblInputPageIndex.Text = "1/2";
            this.lblInputPageIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonInputFirst
            // 
            this.buttonInputFirst.Image = ((System.Drawing.Image)(resources.GetObject("buttonInputFirst.Image")));
            this.buttonInputFirst.Location = new System.Drawing.Point(42, 1);
            this.buttonInputFirst.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInputFirst.Name = "buttonInputFirst";
            this.buttonInputFirst.Size = new System.Drawing.Size(103, 33);
            this.buttonInputFirst.TabIndex = 107;
            this.buttonInputFirst.UseVisualStyleBackColor = true;
            this.buttonInputFirst.Click += new System.EventHandler(this.buttonInputFirst_Click);
            // 
            // buttonInputLast
            // 
            this.buttonInputLast.Image = ((System.Drawing.Image)(resources.GetObject("buttonInputLast.Image")));
            this.buttonInputLast.Location = new System.Drawing.Point(455, 1);
            this.buttonInputLast.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInputLast.Name = "buttonInputLast";
            this.buttonInputLast.Size = new System.Drawing.Size(103, 33);
            this.buttonInputLast.TabIndex = 106;
            this.buttonInputLast.UseVisualStyleBackColor = true;
            this.buttonInputLast.Click += new System.EventHandler(this.buttonInputLast_Click);
            // 
            // buttonInputNext
            // 
            this.buttonInputNext.Image = ((System.Drawing.Image)(resources.GetObject("buttonInputNext.Image")));
            this.buttonInputNext.Location = new System.Drawing.Point(348, 1);
            this.buttonInputNext.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInputNext.Name = "buttonInputNext";
            this.buttonInputNext.Size = new System.Drawing.Size(103, 33);
            this.buttonInputNext.TabIndex = 105;
            this.buttonInputNext.UseVisualStyleBackColor = true;
            this.buttonInputNext.Click += new System.EventHandler(this.buttonInputNext_Click);
            // 
            // buttonInputPrev
            // 
            this.buttonInputPrev.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonInputPrev.Image = ((System.Drawing.Image)(resources.GetObject("buttonInputPrev.Image")));
            this.buttonInputPrev.Location = new System.Drawing.Point(148, 1);
            this.buttonInputPrev.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInputPrev.Name = "buttonInputPrev";
            this.buttonInputPrev.Size = new System.Drawing.Size(103, 33);
            this.buttonInputPrev.TabIndex = 104;
            this.buttonInputPrev.UseVisualStyleBackColor = true;
            this.buttonInputPrev.Click += new System.EventHandler(this.buttonInputPrev_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblOutputPageIndex);
            this.panel3.Controls.Add(this.buttonOutputLast);
            this.panel3.Controls.Add(this.buttonOutputFirst);
            this.panel3.Controls.Add(this.buttonOutputNext);
            this.panel3.Controls.Add(this.buttonOutputPrev);
            this.panel3.Location = new System.Drawing.Point(906, 794);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(603, 40);
            this.panel3.TabIndex = 138;
            // 
            // lblOutputPageIndex
            // 
            this.lblOutputPageIndex.AutoSize = true;
            this.lblOutputPageIndex.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblOutputPageIndex.Location = new System.Drawing.Point(287, 10);
            this.lblOutputPageIndex.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOutputPageIndex.Name = "lblOutputPageIndex";
            this.lblOutputPageIndex.Size = new System.Drawing.Size(32, 16);
            this.lblOutputPageIndex.TabIndex = 115;
            this.lblOutputPageIndex.Text = "1/2";
            this.lblOutputPageIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonOutputLast
            // 
            this.buttonOutputLast.Image = ((System.Drawing.Image)(resources.GetObject("buttonOutputLast.Image")));
            this.buttonOutputLast.Location = new System.Drawing.Point(460, 1);
            this.buttonOutputLast.Margin = new System.Windows.Forms.Padding(2);
            this.buttonOutputLast.Name = "buttonOutputLast";
            this.buttonOutputLast.Size = new System.Drawing.Size(103, 33);
            this.buttonOutputLast.TabIndex = 124;
            this.buttonOutputLast.UseVisualStyleBackColor = true;
            this.buttonOutputLast.Click += new System.EventHandler(this.buttonOutputLast_Click);
            // 
            // buttonOutputFirst
            // 
            this.buttonOutputFirst.Image = ((System.Drawing.Image)(resources.GetObject("buttonOutputFirst.Image")));
            this.buttonOutputFirst.Location = new System.Drawing.Point(47, 1);
            this.buttonOutputFirst.Margin = new System.Windows.Forms.Padding(2);
            this.buttonOutputFirst.Name = "buttonOutputFirst";
            this.buttonOutputFirst.Size = new System.Drawing.Size(103, 33);
            this.buttonOutputFirst.TabIndex = 125;
            this.buttonOutputFirst.UseVisualStyleBackColor = true;
            this.buttonOutputFirst.Click += new System.EventHandler(this.buttonOutputFirst_Click);
            // 
            // buttonOutputNext
            // 
            this.buttonOutputNext.Image = ((System.Drawing.Image)(resources.GetObject("buttonOutputNext.Image")));
            this.buttonOutputNext.Location = new System.Drawing.Point(353, 1);
            this.buttonOutputNext.Margin = new System.Windows.Forms.Padding(2);
            this.buttonOutputNext.Name = "buttonOutputNext";
            this.buttonOutputNext.Size = new System.Drawing.Size(103, 33);
            this.buttonOutputNext.TabIndex = 123;
            this.buttonOutputNext.UseVisualStyleBackColor = true;
            this.buttonOutputNext.Click += new System.EventHandler(this.buttonOutputNext_Click);
            // 
            // buttonOutputPrev
            // 
            this.buttonOutputPrev.Image = ((System.Drawing.Image)(resources.GetObject("buttonOutputPrev.Image")));
            this.buttonOutputPrev.Location = new System.Drawing.Point(154, 1);
            this.buttonOutputPrev.Margin = new System.Windows.Forms.Padding(2);
            this.buttonOutputPrev.Name = "buttonOutputPrev";
            this.buttonOutputPrev.Size = new System.Drawing.Size(103, 33);
            this.buttonOutputPrev.TabIndex = 122;
            this.buttonOutputPrev.UseVisualStyleBackColor = true;
            this.buttonOutputPrev.Click += new System.EventHandler(this.buttonOutputPrev_Click);
            // 
            // InputContact
            // 
            this.InputContact.HeaderText = "Contact";
            this.InputContact.MinimumWidth = 9;
            this.InputContact.Name = "InputContact";
            this.InputContact.ReadOnly = true;
            this.InputContact.Width = 60;
            // 
            // gridInput
            // 
            this.gridInput.AllowUserToAddRows = false;
            this.gridInput.AllowUserToDeleteRows = false;
            this.gridInput.AllowUserToResizeColumns = false;
            this.gridInput.AllowUserToResizeRows = false;
            this.gridInput.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gridInput.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InputStatus,
            this.InputIndex,
            this.InputLabel,
            this.InputName,
            this.InputContact});
            this.gridInput.GridColor = System.Drawing.Color.Gray;
            this.gridInput.Location = new System.Drawing.Point(281, 31);
            this.gridInput.Margin = new System.Windows.Forms.Padding(2);
            this.gridInput.MultiSelect = false;
            this.gridInput.Name = "gridInput";
            this.gridInput.ReadOnly = true;
            this.gridInput.RowHeadersVisible = false;
            this.gridInput.RowHeadersWidth = 72;
            this.gridInput.Size = new System.Drawing.Size(603, 762);
            this.gridInput.TabIndex = 135;
            // 
            // InputStatus
            // 
            this.InputStatus.HeaderText = "Status";
            this.InputStatus.MinimumWidth = 9;
            this.InputStatus.Name = "InputStatus";
            this.InputStatus.ReadOnly = true;
            this.InputStatus.Width = 60;
            // 
            // InputIndex
            // 
            this.InputIndex.HeaderText = "Index";
            this.InputIndex.MinimumWidth = 9;
            this.InputIndex.Name = "InputIndex";
            this.InputIndex.ReadOnly = true;
            this.InputIndex.Width = 50;
            // 
            // InputLabel
            // 
            this.InputLabel.HeaderText = "Label";
            this.InputLabel.MinimumWidth = 9;
            this.InputLabel.Name = "InputLabel";
            this.InputLabel.ReadOnly = true;
            this.InputLabel.Width = 60;
            // 
            // InputName
            // 
            this.InputName.HeaderText = "Name";
            this.InputName.MinimumWidth = 9;
            this.InputName.Name = "InputName";
            this.InputName.ReadOnly = true;
            this.InputName.Width = 340;
            // 
            // OutputStatus
            // 
            this.OutputStatus.HeaderText = "Status";
            this.OutputStatus.MinimumWidth = 9;
            this.OutputStatus.Name = "OutputStatus";
            this.OutputStatus.ReadOnly = true;
            this.OutputStatus.Width = 60;
            // 
            // OutputIndex
            // 
            this.OutputIndex.HeaderText = "Index";
            this.OutputIndex.MinimumWidth = 9;
            this.OutputIndex.Name = "OutputIndex";
            this.OutputIndex.ReadOnly = true;
            this.OutputIndex.Width = 50;
            // 
            // OutputLabel
            // 
            this.OutputLabel.HeaderText = "Label";
            this.OutputLabel.MinimumWidth = 9;
            this.OutputLabel.Name = "OutputLabel";
            this.OutputLabel.ReadOnly = true;
            this.OutputLabel.Width = 60;
            // 
            // OutputName
            // 
            this.OutputName.HeaderText = "Name";
            this.OutputName.MinimumWidth = 9;
            this.OutputName.Name = "OutputName";
            this.OutputName.ReadOnly = true;
            this.OutputName.Width = 340;
            // 
            // OutputContact
            // 
            this.OutputContact.HeaderText = "Contact";
            this.OutputContact.MinimumWidth = 9;
            this.OutputContact.Name = "OutputContact";
            this.OutputContact.ReadOnly = true;
            this.OutputContact.Width = 60;
            // 
            // timerUIUpdate
            // 
            this.timerUIUpdate.Tick += new System.EventHandler(this.timerUIUpdate_Tick);
            // 
            // gridOutput
            // 
            this.gridOutput.AllowUserToAddRows = false;
            this.gridOutput.AllowUserToDeleteRows = false;
            this.gridOutput.AllowUserToResizeColumns = false;
            this.gridOutput.AllowUserToResizeRows = false;
            this.gridOutput.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gridOutput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOutput.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OutputStatus,
            this.OutputIndex,
            this.OutputLabel,
            this.OutputName,
            this.OutputContact});
            this.gridOutput.GridColor = System.Drawing.Color.Gray;
            this.gridOutput.Location = new System.Drawing.Point(906, 31);
            this.gridOutput.Margin = new System.Windows.Forms.Padding(2);
            this.gridOutput.MultiSelect = false;
            this.gridOutput.Name = "gridOutput";
            this.gridOutput.ReadOnly = true;
            this.gridOutput.RowHeadersVisible = false;
            this.gridOutput.RowHeadersWidth = 72;
            this.gridOutput.Size = new System.Drawing.Size(603, 762);
            this.gridOutput.TabIndex = 137;
            this.gridOutput.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.GridOutput_CellMouseClick);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Navy;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("굴림", 14.14286F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(906, 2);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(603, 30);
            this.label2.TabIndex = 140;
            this.label2.Text = "Output";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Navy;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(281, 2);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(603, 30);
            this.label1.TabIndex = 139;
            this.label1.Text = "Input";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MaintenanceDioForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1890, 836);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.gridInput);
            this.Controls.Add(this.gridOutput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MaintenanceDioForm";
            this.Text = "MaintenanceDioForm";
            this.Shown += new System.EventHandler(this.MaintenanceDioForm_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOutput)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInputPageIndex;
        private System.Windows.Forms.Button buttonInputFirst;
        private System.Windows.Forms.Button buttonInputLast;
        private System.Windows.Forms.Button buttonInputNext;
        private System.Windows.Forms.Button buttonInputPrev;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblOutputPageIndex;
        private System.Windows.Forms.Button buttonOutputLast;
        private System.Windows.Forms.Button buttonOutputFirst;
        private System.Windows.Forms.Button buttonOutputNext;
        private System.Windows.Forms.Button buttonOutputPrev;
        private System.Windows.Forms.DataGridViewTextBoxColumn InputContact;
        private System.Windows.Forms.DataGridView gridInput;
        private System.Windows.Forms.DataGridViewImageColumn InputStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn InputIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn InputLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn InputName;
        private System.Windows.Forms.DataGridViewImageColumn OutputStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn OutputIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn OutputLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn OutputName;
        private System.Windows.Forms.DataGridViewTextBoxColumn OutputContact;
        private System.Windows.Forms.Timer timerUIUpdate;
        private System.Windows.Forms.DataGridView gridOutput;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}