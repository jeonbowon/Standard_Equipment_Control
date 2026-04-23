namespace TrimControl
{
    partial class MainFrame
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrame));
            this.lblRecipeID = new System.Windows.Forms.Label();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnMaintenance = new System.Windows.Forms.Button();
            this.btnRecipe = new System.Windows.Forms.Button();
            this.btnMain = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserLevel = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblMotion = new System.Windows.Forms.Label();
            this.lblEqpStatus = new System.Windows.Forms.Label();
            this.pnlChildView = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecipeID
            // 
            this.lblRecipeID.BackColor = System.Drawing.Color.White;
            this.lblRecipeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRecipeID.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecipeID.Location = new System.Drawing.Point(667, 33);
            this.lblRecipeID.Name = "lblRecipeID";
            this.lblRecipeID.Size = new System.Drawing.Size(195, 31);
            this.lblRecipeID.TabIndex = 23;
            this.lblRecipeID.Text = "-";
            this.lblRecipeID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRecipe
            // 
            this.lblRecipe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblRecipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRecipe.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecipe.ForeColor = System.Drawing.Color.Black;
            this.lblRecipe.Location = new System.Drawing.Point(667, 5);
            this.lblRecipe.Name = "lblRecipe";
            this.lblRecipe.Size = new System.Drawing.Size(195, 28);
            this.lblRecipe.TabIndex = 22;
            this.lblRecipe.Text = "PC Recipe";
            this.lblRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnHistory);
            this.panel1.Controls.Add(this.btnConfig);
            this.panel1.Controls.Add(this.btnMaintenance);
            this.panel1.Controls.Add(this.btnRecipe);
            this.panel1.Controls.Add(this.btnMain);
            this.panel1.Font = new System.Drawing.Font("Symbol", 8.25F);
            this.panel1.Location = new System.Drawing.Point(2, 962);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1900, 76);
            this.panel1.TabIndex = 25;
            // 
            // btnHistory
            // 
            this.btnHistory.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.Location = new System.Drawing.Point(638, 4);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(146, 65);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "History";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnConfig
            // 
            this.btnConfig.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfig.Location = new System.Drawing.Point(486, 4);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(146, 65);
            this.btnConfig.TabIndex = 3;
            this.btnConfig.Text = "Configure";
            this.btnConfig.UseVisualStyleBackColor = false;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // btnMaintenance
            // 
            this.btnMaintenance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaintenance.Location = new System.Drawing.Point(334, 4);
            this.btnMaintenance.Name = "btnMaintenance";
            this.btnMaintenance.Size = new System.Drawing.Size(146, 65);
            this.btnMaintenance.TabIndex = 2;
            this.btnMaintenance.Text = "Maintenance";
            this.btnMaintenance.UseVisualStyleBackColor = false;
            this.btnMaintenance.Click += new System.EventHandler(this.btnMaintenance_Click);
            // 
            // btnRecipe
            // 
            this.btnRecipe.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecipe.Location = new System.Drawing.Point(182, 4);
            this.btnRecipe.Name = "btnRecipe";
            this.btnRecipe.Size = new System.Drawing.Size(146, 65);
            this.btnRecipe.TabIndex = 1;
            this.btnRecipe.Text = "Recipe";
            this.btnRecipe.UseVisualStyleBackColor = false;
            this.btnRecipe.Click += new System.EventHandler(this.btnRecipe_Click);
            // 
            // btnMain
            // 
            this.btnMain.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.Location = new System.Drawing.Point(30, 4);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(146, 65);
            this.btnMain.TabIndex = 0;
            this.btnMain.Text = "Main";
            this.btnMain.UseVisualStyleBackColor = false;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(864, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(389, 28);
            this.label3.TabIndex = 20;
            this.label3.Text = "Status";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserLevel
            // 
            this.lblUserLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUserLevel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblUserLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblUserLevel.ForeColor = System.Drawing.Color.Transparent;
            this.lblUserLevel.Location = new System.Drawing.Point(193, 36);
            this.lblUserLevel.Name = "lblUserLevel";
            this.lblUserLevel.Size = new System.Drawing.Size(192, 28);
            this.lblUserLevel.TabIndex = 19;
            this.lblUserLevel.Text = "Operator";
            this.lblUserLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserID
            // 
            this.lblUserID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblUserID.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblUserID.ForeColor = System.Drawing.Color.Black;
            this.lblUserID.Location = new System.Drawing.Point(193, 5);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(192, 28);
            this.lblUserID.TabIndex = 18;
            this.lblUserID.Text = "User ID";
            this.lblUserID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbLogo
            // 
            this.pbLogo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLogo.BackColor = System.Drawing.Color.White;
            this.pbLogo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pbLogo.Image")));
            this.pbLogo.Location = new System.Drawing.Point(3, 5);
            this.pbLogo.Margin = new System.Windows.Forms.Padding(3, 50, 3, 3);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(189, 60);
            this.pbLogo.TabIndex = 16;
            this.pbLogo.TabStop = false;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.SystemColors.Control;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.lblMotion);
            this.pnlTop.Controls.Add(this.lblRecipeID);
            this.pnlTop.Controls.Add(this.lblRecipe);
            this.pnlTop.Controls.Add(this.label3);
            this.pnlTop.Controls.Add(this.lblUserLevel);
            this.pnlTop.Controls.Add(this.lblUserID);
            this.pnlTop.Controls.Add(this.lblEqpStatus);
            this.pnlTop.Controls.Add(this.pbLogo);
            this.pnlTop.Font = new System.Drawing.Font("Symbol", 8.25F);
            this.pnlTop.Location = new System.Drawing.Point(2, 2);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1900, 72);
            this.pnlTop.TabIndex = 24;
            // 
            // lblMotion
            // 
            this.lblMotion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMotion.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotion.Location = new System.Drawing.Point(864, 33);
            this.lblMotion.Name = "lblMotion";
            this.lblMotion.Size = new System.Drawing.Size(77, 31);
            this.lblMotion.TabIndex = 25;
            this.lblMotion.Text = "Motion";
            this.lblMotion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEqpStatus
            // 
            this.lblEqpStatus.BackColor = System.Drawing.Color.Red;
            this.lblEqpStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEqpStatus.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.lblEqpStatus.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEqpStatus.ForeColor = System.Drawing.Color.White;
            this.lblEqpStatus.Location = new System.Drawing.Point(391, 4);
            this.lblEqpStatus.Name = "lblEqpStatus";
            this.lblEqpStatus.Size = new System.Drawing.Size(270, 60);
            this.lblEqpStatus.TabIndex = 17;
            this.lblEqpStatus.Text = "EQ Status: Down";
            this.lblEqpStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlChildView
            // 
            this.pnlChildView.BackColor = System.Drawing.SystemColors.Control;
            this.pnlChildView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChildView.Font = new System.Drawing.Font("Symbol", 8.25F);
            this.pnlChildView.Location = new System.Drawing.Point(2, 76);
            this.pnlChildView.Name = "pnlChildView";
            this.pnlChildView.Size = new System.Drawing.Size(1900, 885);
            this.pnlChildView.TabIndex = 23;
            // 
            // MainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlChildView);
            this.Name = "MainFrame";
            this.Text = "Trimmer (ver 1.0.0)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrame_FormClosing);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRecipeID;
        private System.Windows.Forms.Label lblRecipe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblUserLevel;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblMotion;
        private System.Windows.Forms.Label lblEqpStatus;
        private System.Windows.Forms.Panel pnlChildView;
        private System.Windows.Forms.Button btnMain;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnMaintenance;
        private System.Windows.Forms.Button btnRecipe;
    }
}

