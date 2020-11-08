namespace MeetUsers
{
    partial class Visits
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Visits));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.usersLogsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersLogsDataSet = new MeetUsers.MeetUsersDataSet5();
            this.dateFrom = new System.Windows.Forms.DateTimePicker();
            this.fromLabel = new System.Windows.Forms.Label();
            this.toLabel = new System.Windows.Forms.Label();
            this.users_logsTableAdapter = new MeetUsers.MeetUsersDataSet5TableAdapters.users_logsTableAdapter();
            this.applyButtton = new System.Windows.Forms.Button();
            this.dateTo = new System.Windows.Forms.DateTimePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBoxShop = new System.Windows.Forms.ComboBox();
            this.shopsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet4 = new MeetUsers.MeetUsersDataSet4();
            this.shopsTableAdapter = new MeetUsers.MeetUsersDataSet4TableAdapters.shopsTableAdapter();
            this.menu1 = new MeetUsers.Menu();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.labelTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.labelTotalPageUsers = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.surnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patronicDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet = new MeetUsers.MeetUsersDataSet();
            this.usersTableAdapter = new MeetUsers.MeetUsersDataSetTableAdapters.usersTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersLogsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersLogsDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shopsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet4)).BeginInit();
            this.tabControl2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 28);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(1233, 445);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.Sorted += new System.EventHandler(this.dataGridView1_Sorted);
            // 
            // usersLogsBindingSource
            // 
            this.usersLogsBindingSource.DataMember = "users logs";
            this.usersLogsBindingSource.DataSource = this.usersLogsDataSet;
            // 
            // usersLogsDataSet
            // 
            this.usersLogsDataSet.DataSetName = "MeetUsersDataSet5";
            this.usersLogsDataSet.Namespace = "http://tempuri.org/MeetUsersDataSet5.xsd";
            this.usersLogsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dateFrom
            // 
            this.dateFrom.CustomFormat = "dd.MM.YYYY";
            this.dateFrom.Location = new System.Drawing.Point(35, 35);
            this.dateFrom.MinDate = new System.DateTime(2020, 8, 1, 0, 0, 0, 0);
            this.dateFrom.Name = "dateFrom";
            this.dateFrom.Size = new System.Drawing.Size(200, 20);
            this.dateFrom.TabIndex = 2;
            this.dateFrom.Value = new System.DateTime(2020, 8, 4, 14, 10, 36, 0);
            // 
            // fromLabel
            // 
            this.fromLabel.AutoSize = true;
            this.fromLabel.Location = new System.Drawing.Point(12, 39);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(17, 13);
            this.fromLabel.TabIndex = 4;
            this.fromLabel.Text = "C:";
            // 
            // toLabel
            // 
            this.toLabel.AutoSize = true;
            this.toLabel.Location = new System.Drawing.Point(258, 39);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(24, 13);
            this.toLabel.TabIndex = 5;
            this.toLabel.Text = "По:";
            // 
            // users_logsTableAdapter
            // 
            this.users_logsTableAdapter.ClearBeforeFill = true;
            // 
            // applyButtton
            // 
            this.applyButtton.Location = new System.Drawing.Point(262, 3);
            this.applyButtton.Name = "applyButtton";
            this.applyButtton.Size = new System.Drawing.Size(75, 23);
            this.applyButtton.TabIndex = 6;
            this.applyButtton.Text = "Применить";
            this.applyButtton.UseVisualStyleBackColor = true;
            this.applyButtton.Click += new System.EventHandler(this.applyButtton_Click);
            // 
            // dateTo
            // 
            this.dateTo.CustomFormat = "dd.MM.YYYY";
            this.dateTo.Location = new System.Drawing.Point(288, 34);
            this.dateTo.MaxDate = new System.DateTime(2050, 1, 1, 0, 0, 0, 0);
            this.dateTo.MinDate = new System.DateTime(2020, 8, 1, 0, 0, 0, 0);
            this.dateTo.Name = "dateTo";
            this.dateTo.Size = new System.Drawing.Size(200, 20);
            this.dateTo.TabIndex = 7;
            this.dateTo.Value = new System.DateTime(2020, 8, 4, 14, 10, 36, 0);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(945, 108);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(261, 337);
            this.textBox1.TabIndex = 8;
            this.textBox1.Visible = false;
            // 
            // comboBoxShop
            // 
            this.comboBoxShop.DataSource = this.shopsBindingSource;
            this.comboBoxShop.DisplayMember = "name";
            this.comboBoxShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxShop.DropDownWidth = 125;
            this.comboBoxShop.FormattingEnabled = true;
            this.comboBoxShop.ItemHeight = 13;
            this.comboBoxShop.Location = new System.Drawing.Point(65, 4);
            this.comboBoxShop.MaxDropDownItems = 30;
            this.comboBoxShop.Name = "comboBoxShop";
            this.comboBoxShop.Size = new System.Drawing.Size(175, 21);
            this.comboBoxShop.TabIndex = 9;
            this.comboBoxShop.ValueMember = "name";
            // 
            // shopsBindingSource
            // 
            this.shopsBindingSource.DataMember = "shops";
            this.shopsBindingSource.DataSource = this.meetUsersDataSet4;
            // 
            // meetUsersDataSet4
            // 
            this.meetUsersDataSet4.DataSetName = "MeetUsersDataSet4";
            this.meetUsersDataSet4.Namespace = "http://tempuri.org/MeetUsersDataSet4.xsd";
            this.meetUsersDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // shopsTableAdapter
            // 
            this.shopsTableAdapter.ClearBeforeFill = true;
            // 
            // menu1
            // 
            this.menu1.Dock = System.Windows.Forms.DockStyle.Top;
            this.menu1.Location = new System.Drawing.Point(0, 0);
            this.menu1.Name = "menu1";
            this.menu1.Size = new System.Drawing.Size(1265, 25);
            this.menu1.TabIndex = 0;
            this.menu1.Load += new System.EventHandler(this.menu1_Load);
            // 
            // tabControl2
            // 
            this.tabControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl2.Controls.Add(this.tabPage1);
            this.tabControl2.Controls.Add(this.tabPage2);
            this.tabControl2.Location = new System.Drawing.Point(12, 55);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1250, 527);
            this.tabControl2.TabIndex = 11;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.labelTotal);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.applyButtton);
            this.tabPage1.Controls.Add(this.comboBoxShop);
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1242, 501);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "По магазинам";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // labelTotal
            // 
            this.labelTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelTotal.AutoSize = true;
            this.labelTotal.Location = new System.Drawing.Point(8, 481);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(53, 13);
            this.labelTotal.TabIndex = 11;
            this.labelTotal.Text = "labelTotal";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Магазин:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.labelTotalPageUsers);
            this.tabPage2.Controls.Add(this.dataGridView3);
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1242, 501);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "По пользователям";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // labelTotalPageUsers
            // 
            this.labelTotalPageUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelTotalPageUsers.AutoSize = true;
            this.labelTotalPageUsers.Location = new System.Drawing.Point(628, 480);
            this.labelTotalPageUsers.Name = "labelTotalPageUsers";
            this.labelTotalPageUsers.Size = new System.Drawing.Size(105, 13);
            this.labelTotalPageUsers.TabIndex = 7;
            this.labelTotalPageUsers.Text = "labelTotalPageUsers";
            // 
            // dataGridView3
            // 
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(627, 6);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.ReadOnly = true;
            this.dataGridView3.RowHeadersVisible = false;
            this.dataGridView3.Size = new System.Drawing.Size(609, 465);
            this.dataGridView3.TabIndex = 6;
            this.dataGridView3.Sorted += new System.EventHandler(this.dataGridView3_Sorted);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AllowUserToOrderColumns = true;
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView2.ColumnHeadersHeight = 40;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.id, this.nameDataGridViewTextBoxColumn, this.surnameDataGridViewTextBoxColumn, this.patronicDataGridViewTextBoxColumn });
            this.dataGridView2.DataSource = this.usersBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(6, 6);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersVisible = false;
            this.dataGridView2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(603, 465);
            this.dataGridView2.TabIndex = 5;
            this.dataGridView2.Click += new System.EventHandler(this.dataGridView2_Click);
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "id";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Имя";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            this.nameDataGridViewTextBoxColumn.Width = 200;
            // 
            // surnameDataGridViewTextBoxColumn
            // 
            this.surnameDataGridViewTextBoxColumn.DataPropertyName = "surname";
            this.surnameDataGridViewTextBoxColumn.HeaderText = "Фамилия";
            this.surnameDataGridViewTextBoxColumn.Name = "surnameDataGridViewTextBoxColumn";
            this.surnameDataGridViewTextBoxColumn.ReadOnly = true;
            this.surnameDataGridViewTextBoxColumn.Width = 200;
            // 
            // patronicDataGridViewTextBoxColumn
            // 
            this.patronicDataGridViewTextBoxColumn.DataPropertyName = "patronic";
            this.patronicDataGridViewTextBoxColumn.HeaderText = "Отчество";
            this.patronicDataGridViewTextBoxColumn.Name = "patronicDataGridViewTextBoxColumn";
            this.patronicDataGridViewTextBoxColumn.ReadOnly = true;
            this.patronicDataGridViewTextBoxColumn.Width = 200;
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "users";
            this.usersBindingSource.DataSource = this.meetUsersDataSet;
            // 
            // meetUsersDataSet
            // 
            this.meetUsersDataSet.DataSetName = "MeetUsersDataSet";
            this.meetUsersDataSet.Namespace = "http://tempuri.org/MeetUsersDataSet.xsd";
            this.meetUsersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // Visits
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1265, 584);
            this.Controls.Add(this.tabControl2);
            this.Controls.Add(this.dateTo);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.dateFrom);
            this.Controls.Add(this.menu1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Visits";
            this.Text = "Отчет посещений";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Visits_FormClosing);
            this.Load += new System.EventHandler(this.Visits_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersLogsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersLogsDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shopsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet4)).EndInit();
            this.tabControl2.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private MeetUsers.Menu menu1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dateFrom;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.Label toLabel;
        private MeetUsersDataSet5 usersLogsDataSet;
        private System.Windows.Forms.BindingSource usersLogsBindingSource;
        private MeetUsersDataSet5TableAdapters.users_logsTableAdapter users_logsTableAdapter;
        private System.Windows.Forms.Button applyButtton;
        private System.Windows.Forms.DateTimePicker dateTo;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBoxShop;
        private MeetUsersDataSet4 meetUsersDataSet4;
        private System.Windows.Forms.BindingSource shopsBindingSource;
        private MeetUsersDataSet4TableAdapters.shopsTableAdapter shopsTableAdapter;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private MeetUsersDataSet meetUsersDataSet;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private MeetUsersDataSetTableAdapters.usersTableAdapter usersTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Label labelTotalPageUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn surnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn patronicDataGridViewTextBoxColumn;
    }
}