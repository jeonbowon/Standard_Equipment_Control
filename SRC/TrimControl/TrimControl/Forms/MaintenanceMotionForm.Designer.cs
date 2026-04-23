namespace TrimControl.Forms
{
    partial class MaintenanceMotionForm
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
            this.pnlChild = new System.Windows.Forms.Panel();
            this.btnServoOnAll = new System.Windows.Forms.Button();
            this.label_Ajin_Axis = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnJogMiddleSpeed = new System.Windows.Forms.Button();
            this.btnJogLowSpeed = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.btnAbsMove = new System.Windows.Forms.Button();
            this.btnPRelMove = new System.Windows.Forms.Button();
            this.btnNRelMove = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnAlarmReset = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.btnJogPMove = new System.Windows.Forms.Button();
            this.btnJogNMove = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnServoOff = new System.Windows.Forms.Button();
            this.btnServoOn = new System.Windows.Forms.Button();
            this.gridMotion = new System.Windows.Forms.DataGridView();
            this.StageIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StageName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Servo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HomeSensor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MLimit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PLimit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Inpos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HomeDone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Alarm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Busy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer_Display = new System.Windows.Forms.Timer(this.components);
            this.pnlChild.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotion)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlChild
            // 
            this.pnlChild.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChild.Controls.Add(this.btnServoOnAll);
            this.pnlChild.Controls.Add(this.label_Ajin_Axis);
            this.pnlChild.Controls.Add(this.groupBox4);
            this.pnlChild.Controls.Add(this.groupBox3);
            this.pnlChild.Controls.Add(this.groupBox2);
            this.pnlChild.Controls.Add(this.groupBox9);
            this.pnlChild.Controls.Add(this.groupBox1);
            this.pnlChild.Controls.Add(this.gridMotion);
            this.pnlChild.Location = new System.Drawing.Point(2, 2);
            this.pnlChild.Name = "pnlChild";
            this.pnlChild.Size = new System.Drawing.Size(1885, 832);
            this.pnlChild.TabIndex = 119;
            // 
            // btnServoOnAll
            // 
            this.btnServoOnAll.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoOnAll.Image = global::TrimControl.Properties.Resources.On;
            this.btnServoOnAll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServoOnAll.Location = new System.Drawing.Point(1529, 660);
            this.btnServoOnAll.Name = "btnServoOnAll";
            this.btnServoOnAll.Size = new System.Drawing.Size(246, 57);
            this.btnServoOnAll.TabIndex = 134;
            this.btnServoOnAll.Text = "All On";
            this.btnServoOnAll.UseVisualStyleBackColor = true;
            this.btnServoOnAll.Click += new System.EventHandler(this.btnServoOnAll_Click);
            // 
            // label_Ajin_Axis
            // 
            this.label_Ajin_Axis.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Ajin_Axis.ForeColor = System.Drawing.Color.Magenta;
            this.label_Ajin_Axis.Location = new System.Drawing.Point(1545, 531);
            this.label_Ajin_Axis.Name = "label_Ajin_Axis";
            this.label_Ajin_Axis.Size = new System.Drawing.Size(190, 92);
            this.label_Ajin_Axis.TabIndex = 133;
            this.label_Ajin_Axis.Text = "--";
            this.label_Ajin_Axis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnJogMiddleSpeed);
            this.groupBox4.Controls.Add(this.btnJogLowSpeed);
            this.groupBox4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(1186, 629);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(326, 104);
            this.groupBox4.TabIndex = 132;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Jog Velocity";
            // 
            // btnJogMiddleSpeed
            // 
            this.btnJogMiddleSpeed.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogMiddleSpeed.Image = global::TrimControl.Properties.Resources.Middle;
            this.btnJogMiddleSpeed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnJogMiddleSpeed.Location = new System.Drawing.Point(164, 31);
            this.btnJogMiddleSpeed.Name = "btnJogMiddleSpeed";
            this.btnJogMiddleSpeed.Size = new System.Drawing.Size(141, 57);
            this.btnJogMiddleSpeed.TabIndex = 126;
            this.btnJogMiddleSpeed.Text = "Middle";
            this.btnJogMiddleSpeed.UseVisualStyleBackColor = true;
            this.btnJogMiddleSpeed.Click += new System.EventHandler(this.btnJogMiddleSpeed_Click);
            // 
            // btnJogLowSpeed
            // 
            this.btnJogLowSpeed.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogLowSpeed.Image = global::TrimControl.Properties.Resources.Low;
            this.btnJogLowSpeed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnJogLowSpeed.Location = new System.Drawing.Point(17, 31);
            this.btnJogLowSpeed.Name = "btnJogLowSpeed";
            this.btnJogLowSpeed.Size = new System.Drawing.Size(141, 57);
            this.btnJogLowSpeed.TabIndex = 125;
            this.btnJogLowSpeed.Text = "Low";
            this.btnJogLowSpeed.UseVisualStyleBackColor = true;
            this.btnJogLowSpeed.Click += new System.EventHandler(this.btnJogLowSpeed_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnDown);
            this.groupBox3.Controls.Add(this.btnUp);
            this.groupBox3.Controls.Add(this.txtPosition);
            this.groupBox3.Controls.Add(this.btnAbsMove);
            this.groupBox3.Controls.Add(this.btnPRelMove);
            this.groupBox3.Controls.Add(this.btnNRelMove);
            this.groupBox3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(584, 629);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(577, 180);
            this.groupBox3.TabIndex = 129;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Relative Move";
            // 
            // btnDown
            // 
            this.btnDown.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDown.Image = global::TrimControl.Properties.Resources.Down;
            this.btnDown.Location = new System.Drawing.Point(423, 103);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(141, 57);
            this.btnDown.TabIndex = 128;
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnUp
            // 
            this.btnUp.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUp.Image = global::TrimControl.Properties.Resources.Up;
            this.btnUp.Location = new System.Drawing.Point(276, 103);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(141, 57);
            this.btnUp.TabIndex = 127;
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // txtPosition
            // 
            this.txtPosition.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPosition.Location = new System.Drawing.Point(70, 42);
            this.txtPosition.Margin = new System.Windows.Forms.Padding(2);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(139, 33);
            this.txtPosition.TabIndex = 130;
            this.txtPosition.Text = "0";
            this.txtPosition.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAbsMove
            // 
            this.btnAbsMove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbsMove.Image = global::TrimControl.Properties.Resources.Absolute;
            this.btnAbsMove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbsMove.Location = new System.Drawing.Point(17, 103);
            this.btnAbsMove.Name = "btnAbsMove";
            this.btnAbsMove.Size = new System.Drawing.Size(246, 57);
            this.btnAbsMove.TabIndex = 131;
            this.btnAbsMove.Text = "Absolute";
            this.btnAbsMove.UseVisualStyleBackColor = true;
            this.btnAbsMove.Click += new System.EventHandler(this.btnAbsMove_Click);
            // 
            // btnPRelMove
            // 
            this.btnPRelMove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPRelMove.Image = global::TrimControl.Properties.Resources.Plus;
            this.btnPRelMove.Location = new System.Drawing.Point(423, 31);
            this.btnPRelMove.Name = "btnPRelMove";
            this.btnPRelMove.Size = new System.Drawing.Size(141, 57);
            this.btnPRelMove.TabIndex = 126;
            this.btnPRelMove.UseVisualStyleBackColor = true;
            this.btnPRelMove.Click += new System.EventHandler(this.btnPRelMove_Click);
            // 
            // btnNRelMove
            // 
            this.btnNRelMove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNRelMove.Image = global::TrimControl.Properties.Resources.Minus;
            this.btnNRelMove.Location = new System.Drawing.Point(276, 31);
            this.btnNRelMove.Name = "btnNRelMove";
            this.btnNRelMove.Size = new System.Drawing.Size(141, 57);
            this.btnNRelMove.TabIndex = 125;
            this.btnNRelMove.UseVisualStyleBackColor = true;
            this.btnNRelMove.Click += new System.EventHandler(this.btnNRelMove_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnStop);
            this.groupBox2.Controls.Add(this.btnAlarmReset);
            this.groupBox2.Controls.Add(this.btnHome);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(584, 519);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(928, 104);
            this.groupBox2.TabIndex = 128;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Servo";
            // 
            // btnStop
            // 
            this.btnStop.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.Image = global::TrimControl.Properties.Resources.Stop;
            this.btnStop.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStop.Location = new System.Drawing.Point(619, 31);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(246, 57);
            this.btnStop.TabIndex = 127;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnAlarmReset
            // 
            this.btnAlarmReset.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlarmReset.Image = global::TrimControl.Properties.Resources.Reset;
            this.btnAlarmReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlarmReset.Location = new System.Drawing.Point(318, 31);
            this.btnAlarmReset.Name = "btnAlarmReset";
            this.btnAlarmReset.Size = new System.Drawing.Size(246, 57);
            this.btnAlarmReset.TabIndex = 126;
            this.btnAlarmReset.Text = "Alarm Reset";
            this.btnAlarmReset.UseVisualStyleBackColor = true;
            this.btnAlarmReset.Click += new System.EventHandler(this.btnAlarmReset_Click);
            // 
            // btnHome
            // 
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Image = global::TrimControl.Properties.Resources.Home;
            this.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Location = new System.Drawing.Point(17, 31);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(246, 57);
            this.btnHome.TabIndex = 125;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.btnJogPMove);
            this.groupBox9.Controls.Add(this.btnJogNMove);
            this.groupBox9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox9.Location = new System.Drawing.Point(2, 627);
            this.groupBox9.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox9.Size = new System.Drawing.Size(557, 104);
            this.groupBox9.TabIndex = 127;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Jog Move";
            // 
            // btnJogPMove
            // 
            this.btnJogPMove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogPMove.Image = global::TrimControl.Properties.Resources.Plus;
            this.btnJogPMove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnJogPMove.Location = new System.Drawing.Point(295, 30);
            this.btnJogPMove.Name = "btnJogPMove";
            this.btnJogPMove.Size = new System.Drawing.Size(246, 57);
            this.btnJogPMove.TabIndex = 129;
            this.btnJogPMove.Text = "On";
            this.btnJogPMove.UseVisualStyleBackColor = true;
            this.btnJogPMove.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogPMove_MouseDown);
            this.btnJogPMove.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJogPMove_MouseUp);
            // 
            // btnJogNMove
            // 
            this.btnJogNMove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogNMove.Image = global::TrimControl.Properties.Resources.Minus;
            this.btnJogNMove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnJogNMove.Location = new System.Drawing.Point(17, 30);
            this.btnJogNMove.Name = "btnJogNMove";
            this.btnJogNMove.Size = new System.Drawing.Size(246, 57);
            this.btnJogNMove.TabIndex = 128;
            this.btnJogNMove.Text = "On";
            this.btnJogNMove.UseVisualStyleBackColor = true;
            this.btnJogNMove.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogNMove_MouseDown);
            this.btnJogNMove.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJogNMove_MouseUp);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnServoOff);
            this.groupBox1.Controls.Add(this.btnServoOn);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 519);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(557, 104);
            this.groupBox1.TabIndex = 124;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Servo";
            // 
            // btnServoOff
            // 
            this.btnServoOff.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoOff.Image = global::TrimControl.Properties.Resources.Off;
            this.btnServoOff.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServoOff.Location = new System.Drawing.Point(295, 31);
            this.btnServoOff.Name = "btnServoOff";
            this.btnServoOff.Size = new System.Drawing.Size(246, 57);
            this.btnServoOff.TabIndex = 126;
            this.btnServoOff.Text = "On";
            this.btnServoOff.UseVisualStyleBackColor = true;
            this.btnServoOff.Click += new System.EventHandler(this.btnServoOff_Click);
            // 
            // btnServoOn
            // 
            this.btnServoOn.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoOn.Image = global::TrimControl.Properties.Resources.On;
            this.btnServoOn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServoOn.Location = new System.Drawing.Point(17, 31);
            this.btnServoOn.Name = "btnServoOn";
            this.btnServoOn.Size = new System.Drawing.Size(246, 57);
            this.btnServoOn.TabIndex = 125;
            this.btnServoOn.Text = "On";
            this.btnServoOn.UseVisualStyleBackColor = true;
            this.btnServoOn.Click += new System.EventHandler(this.btnServoOn_Click);
            // 
            // gridMotion
            // 
            this.gridMotion.AllowUserToAddRows = false;
            this.gridMotion.AllowUserToDeleteRows = false;
            this.gridMotion.AllowUserToResizeColumns = false;
            this.gridMotion.AllowUserToResizeRows = false;
            this.gridMotion.BackgroundColor = System.Drawing.Color.White;
            this.gridMotion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMotion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StageIndex,
            this.StageName,
            this.Servo,
            this.Position,
            this.HomeSensor,
            this.MLimit,
            this.PLimit,
            this.Inpos,
            this.HomeDone,
            this.Alarm,
            this.Busy});
            this.gridMotion.GridColor = System.Drawing.Color.Gray;
            this.gridMotion.Location = new System.Drawing.Point(2, 2);
            this.gridMotion.Margin = new System.Windows.Forms.Padding(2);
            this.gridMotion.MultiSelect = false;
            this.gridMotion.Name = "gridMotion";
            this.gridMotion.ReadOnly = true;
            this.gridMotion.RowHeadersVisible = false;
            this.gridMotion.RowHeadersWidth = 72;
            this.gridMotion.Size = new System.Drawing.Size(1879, 513);
            this.gridMotion.TabIndex = 104;
            // 
            // StageIndex
            // 
            this.StageIndex.HeaderText = "Index";
            this.StageIndex.MinimumWidth = 9;
            this.StageIndex.Name = "StageIndex";
            this.StageIndex.ReadOnly = true;
            this.StageIndex.Width = 70;
            // 
            // StageName
            // 
            this.StageName.HeaderText = "Name";
            this.StageName.MinimumWidth = 9;
            this.StageName.Name = "StageName";
            this.StageName.ReadOnly = true;
            this.StageName.Width = 380;
            // 
            // Servo
            // 
            this.Servo.HeaderText = "Servo";
            this.Servo.MinimumWidth = 9;
            this.Servo.Name = "Servo";
            this.Servo.ReadOnly = true;
            this.Servo.Width = 170;
            // 
            // Position
            // 
            this.Position.HeaderText = "Position";
            this.Position.MinimumWidth = 9;
            this.Position.Name = "Position";
            this.Position.ReadOnly = true;
            this.Position.Width = 170;
            // 
            // HomeSensor
            // 
            this.HomeSensor.HeaderText = "Home Sensor";
            this.HomeSensor.MinimumWidth = 9;
            this.HomeSensor.Name = "HomeSensor";
            this.HomeSensor.ReadOnly = true;
            this.HomeSensor.Width = 170;
            // 
            // MLimit
            // 
            this.MLimit.HeaderText = "-Limit";
            this.MLimit.MinimumWidth = 9;
            this.MLimit.Name = "MLimit";
            this.MLimit.ReadOnly = true;
            this.MLimit.Width = 170;
            // 
            // PLimit
            // 
            this.PLimit.HeaderText = "+Limit";
            this.PLimit.MinimumWidth = 9;
            this.PLimit.Name = "PLimit";
            this.PLimit.ReadOnly = true;
            this.PLimit.Width = 170;
            // 
            // Inpos
            // 
            this.Inpos.HeaderText = "Inpos";
            this.Inpos.MinimumWidth = 9;
            this.Inpos.Name = "Inpos";
            this.Inpos.ReadOnly = true;
            this.Inpos.Width = 170;
            // 
            // HomeDone
            // 
            this.HomeDone.HeaderText = "Home Done";
            this.HomeDone.MinimumWidth = 9;
            this.HomeDone.Name = "HomeDone";
            this.HomeDone.ReadOnly = true;
            this.HomeDone.Width = 170;
            // 
            // Alarm
            // 
            this.Alarm.HeaderText = "Alarm";
            this.Alarm.Name = "Alarm";
            this.Alarm.ReadOnly = true;
            // 
            // Busy
            // 
            this.Busy.HeaderText = "Busy";
            this.Busy.Name = "Busy";
            this.Busy.ReadOnly = true;
            // 
            // timer_Display
            // 
            this.timer_Display.Enabled = true;
            this.timer_Display.Interval = 500;
            this.timer_Display.Tick += new System.EventHandler(this.timer_Display_Tick);
            // 
            // MaintenanceMotionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1890, 836);
            this.Controls.Add(this.pnlChild);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MaintenanceMotionForm";
            this.Text = "MaintenanceMotionForm";
            this.pnlChild.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMotion)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlChild;
        private System.Windows.Forms.DataGridView gridMotion;
        private System.Windows.Forms.DataGridViewTextBoxColumn StageIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn StageName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Servo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Position;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomeSensor;
        private System.Windows.Forms.DataGridViewTextBoxColumn MLimit;
        private System.Windows.Forms.DataGridViewTextBoxColumn PLimit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inpos;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomeDone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Alarm;
        private System.Windows.Forms.DataGridViewTextBoxColumn Busy;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnServoOn;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.Button btnJogPMove;
        private System.Windows.Forms.Button btnJogNMove;
        private System.Windows.Forms.Button btnServoOff;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnPRelMove;
        private System.Windows.Forms.Button btnNRelMove;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnAlarmReset;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnJogMiddleSpeed;
        private System.Windows.Forms.Button btnJogLowSpeed;
        private System.Windows.Forms.Button btnAbsMove;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label label_Ajin_Axis;
        private System.Windows.Forms.Timer timer_Display;
        private System.Windows.Forms.Button btnServoOnAll;
    }
}