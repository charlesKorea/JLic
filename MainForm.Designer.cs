namespace JLicManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblHelp = new System.Windows.Forms.Label();
            this.btnFromExcel = new MaterialSkin.Controls.MaterialButton();
            this.btnLoad = new MaterialSkin.Controls.MaterialButton();
            this.btnTemplate = new MaterialSkin.Controls.MaterialButton();
            this.lblSource = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colRow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApps = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblMac = new System.Windows.Forms.Label();
            this.txtMac = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.lblApps = new System.Windows.Forms.Label();
            this.txtApps = new System.Windows.Forms.TextBox();
            this.chkExpire = new System.Windows.Forms.CheckBox();
            this.dtpExpire = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new MaterialSkin.Controls.MaterialButton();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.btnBrowse = new MaterialSkin.Controls.MaterialButton();
            this.btnGenerate = new MaterialSkin.Controls.MaterialButton();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHelp
            // 
            this.lblHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHelp.Location = new System.Drawing.Point(18, 72);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(984, 36);
            this.lblHelp.TabIndex = 0;
            this.lblHelp.Text = "기본은 열려 있는 엑셀에서 취합합니다. MAC은 AA-BB-.. / AA:BB:.. / AABB.. 모두 같습니다. 앱은 JLic.Core.dll + Lic\\jlab.lic 만 배포하고 LicenseApi.Verify(앱코드) 로 검증하세요.";
            // 
            // btnFromExcel
            // 
            this.btnFromExcel.AutoSize = false;
            this.btnFromExcel.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnFromExcel.HighEmphasis = true;
            this.btnFromExcel.Location = new System.Drawing.Point(18, 112);
            this.btnFromExcel.Name = "btnFromExcel";
            this.btnFromExcel.Size = new System.Drawing.Size(168, 36);
            this.btnFromExcel.TabIndex = 1;
            this.btnFromExcel.Text = "열린 엑셀 취합";
            this.btnFromExcel.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFromExcel.UseVisualStyleBackColor = true;
            this.btnFromExcel.Click += new System.EventHandler(this.btnFromExcel_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.AutoSize = false;
            this.btnLoad.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLoad.HighEmphasis = false;
            this.btnLoad.Location = new System.Drawing.Point(194, 112);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(130, 36);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "파일 불러오기";
            this.btnLoad.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnTemplate
            // 
            this.btnTemplate.AutoSize = false;
            this.btnTemplate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTemplate.HighEmphasis = false;
            this.btnTemplate.Location = new System.Drawing.Point(332, 112);
            this.btnTemplate.Name = "btnTemplate";
            this.btnTemplate.Size = new System.Drawing.Size(130, 36);
            this.btnTemplate.TabIndex = 3;
            this.btnTemplate.Text = "템플릿 저장";
            this.btnTemplate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnTemplate.UseVisualStyleBackColor = true;
            this.btnTemplate.Click += new System.EventHandler(this.btnTemplate_Click);
            // 
            // lblSource
            // 
            this.lblSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSource.Location = new System.Drawing.Point(470, 120);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(532, 23);
            this.lblSource.TabIndex = 4;
            this.lblSource.Text = "엑셀을 연 뒤 [열린 엑셀 취합] 또는 시작 시 자동 취합";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRow,
            this.colMac,
            this.colName,
            this.colGroup,
            this.colApps,
            this.colExpire,
            this.colStatus});
            this.dgvUsers.Location = new System.Drawing.Point(18, 158);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(984, 290);
            this.dgvUsers.TabIndex = 4;
            // 
            // colRow
            // 
            this.colRow.FillWeight = 40F;
            this.colRow.HeaderText = "행";
            this.colRow.Name = "colRow";
            this.colRow.ReadOnly = true;
            // 
            // colMac
            // 
            this.colMac.FillWeight = 90F;
            this.colMac.HeaderText = "MAC";
            this.colMac.Name = "colMac";
            this.colMac.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.FillWeight = 80F;
            this.colName.HeaderText = "이름";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colGroup
            // 
            this.colGroup.FillWeight = 70F;
            this.colGroup.HeaderText = "권한";
            this.colGroup.Name = "colGroup";
            this.colGroup.ReadOnly = true;
            // 
            // colApps
            // 
            this.colApps.FillWeight = 90F;
            this.colApps.HeaderText = "앱";
            this.colApps.Name = "colApps";
            this.colApps.ReadOnly = true;
            // 
            // colExpire
            // 
            this.colExpire.FillWeight = 80F;
            this.colExpire.HeaderText = "만료일";
            this.colExpire.Name = "colExpire";
            this.colExpire.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 180F;
            this.colStatus.HeaderText = "검사";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // grpAdd
            // 
            this.grpAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAdd.Controls.Add(this.lblMac);
            this.grpAdd.Controls.Add(this.txtMac);
            this.grpAdd.Controls.Add(this.lblName);
            this.grpAdd.Controls.Add(this.txtName);
            this.grpAdd.Controls.Add(this.lblGroup);
            this.grpAdd.Controls.Add(this.cmbGroup);
            this.grpAdd.Controls.Add(this.lblApps);
            this.grpAdd.Controls.Add(this.txtApps);
            this.grpAdd.Controls.Add(this.chkExpire);
            this.grpAdd.Controls.Add(this.dtpExpire);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpAdd.Location = new System.Drawing.Point(18, 456);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(984, 78);
            this.grpAdd.TabIndex = 5;
            this.grpAdd.TabStop = false;
            this.grpAdd.Text = "한 명 추가";
            // 
            // lblMac
            // 
            this.lblMac.AutoSize = true;
            this.lblMac.Location = new System.Drawing.Point(12, 22);
            this.lblMac.Name = "lblMac";
            this.lblMac.Size = new System.Drawing.Size(31, 12);
            this.lblMac.TabIndex = 0;
            this.lblMac.Text = "MAC";
            // 
            // txtMac
            // 
            this.txtMac.Location = new System.Drawing.Point(12, 40);
            this.txtMac.Name = "txtMac";
            this.txtMac.Size = new System.Drawing.Size(140, 21);
            this.txtMac.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(164, 22);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(29, 12);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "이름";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(164, 40);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(120, 21);
            this.txtName.TabIndex = 3;
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Location = new System.Drawing.Point(296, 22);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(29, 12);
            this.lblGroup.TabIndex = 4;
            this.lblGroup.Text = "권한";
            // 
            // cmbGroup
            // 
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Location = new System.Drawing.Point(296, 40);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(100, 20);
            this.cmbGroup.TabIndex = 5;
            // 
            // lblApps
            // 
            this.lblApps.AutoSize = true;
            this.lblApps.Location = new System.Drawing.Point(408, 22);
            this.lblApps.Name = "lblApps";
            this.lblApps.Size = new System.Drawing.Size(73, 12);
            this.lblApps.TabIndex = 6;
            this.lblApps.Text = "앱 (AL|JP)";
            // 
            // txtApps
            // 
            this.txtApps.Location = new System.Drawing.Point(408, 40);
            this.txtApps.Name = "txtApps";
            this.txtApps.Size = new System.Drawing.Size(140, 21);
            this.txtApps.TabIndex = 7;
            this.txtApps.Text = "BAM";
            // 
            // chkExpire
            // 
            this.chkExpire.AutoSize = true;
            this.chkExpire.Checked = true;
            this.chkExpire.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExpire.Location = new System.Drawing.Point(560, 21);
            this.chkExpire.Name = "chkExpire";
            this.chkExpire.Size = new System.Drawing.Size(76, 16);
            this.chkExpire.TabIndex = 8;
            this.chkExpire.Text = "만료일";
            this.chkExpire.UseVisualStyleBackColor = true;
            this.chkExpire.CheckedChanged += new System.EventHandler(this.chkExpire_CheckedChanged);
            // 
            // dtpExpire
            // 
            this.dtpExpire.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpire.Location = new System.Drawing.Point(560, 40);
            this.dtpExpire.Name = "dtpExpire";
            this.dtpExpire.Size = new System.Drawing.Size(120, 21);
            this.dtpExpire.TabIndex = 9;
            // 
            // btnAdd
            // 
            this.btnAdd.AutoSize = false;
            this.btnAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAdd.HighEmphasis = true;
            this.btnAdd.Location = new System.Drawing.Point(700, 32);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 36);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "행 추가";
            this.btnAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblOutput
            // 
            this.lblOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(18, 548);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(81, 12);
            this.lblOutput.TabIndex = 6;
            this.lblOutput.Text = "출력 jlab.lic";
            // 
            // txtOutput
            // 
            this.txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutput.Location = new System.Drawing.Point(18, 566);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(700, 21);
            this.txtOutput.TabIndex = 7;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowse.AutoSize = false;
            this.btnBrowse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBrowse.HighEmphasis = false;
            this.btnBrowse.Location = new System.Drawing.Point(730, 556);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(110, 36);
            this.btnBrowse.TabIndex = 8;
            this.btnBrowse.Text = "찾아보기";
            this.btnBrowse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnGenerate
            // 
            this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerate.AutoSize = false;
            this.btnGenerate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnGenerate.HighEmphasis = true;
            this.btnGenerate.Location = new System.Drawing.Point(852, 556);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(150, 36);
            this.btnGenerate.TabIndex = 9;
            this.btnGenerate.Text = "라이선스 생성";
            this.btnGenerate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(18, 598);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(103, 12);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "총 0명 / 유효 0";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 628);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.lblSource);
            this.Controls.Add(this.btnTemplate);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnFromExcel);
            this.Controls.Add(this.lblHelp);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "jLM License Generator";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHelp;
        private MaterialSkin.Controls.MaterialButton btnFromExcel;
        private MaterialSkin.Controls.MaterialButton btnLoad;
        private MaterialSkin.Controls.MaterialButton btnTemplate;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApps;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpire;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblMac;
        private System.Windows.Forms.TextBox txtMac;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label lblApps;
        private System.Windows.Forms.TextBox txtApps;
        private System.Windows.Forms.CheckBox chkExpire;
        private System.Windows.Forms.DateTimePicker dtpExpire;
        private MaterialSkin.Controls.MaterialButton btnAdd;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private MaterialSkin.Controls.MaterialButton btnBrowse;
        private MaterialSkin.Controls.MaterialButton btnGenerate;
        private System.Windows.Forms.Label lblStatus;
    }
}
