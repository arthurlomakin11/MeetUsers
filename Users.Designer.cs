namespace MeetUsers
{
    partial class Users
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Users));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.save = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.duties = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet = new MeetUsers.MeetUsersDataSet();
            this.usersTypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet1 = new MeetUsers.MeetUsersDataSet1();
            this.users_typesTableAdapter = new MeetUsers.MeetUsersDataSet1TableAdapters.users_typesTableAdapter();
            this.dataGridViewWageRate = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workeridDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.shopDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.shopsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet4 = new MeetUsers.MeetUsersDataSet4();
            this.typeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.wageRateTypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meetUsersDataSet3 = new MeetUsers.MeetUsersDataSet3();
            this.rateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datestartDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fKwageRateusersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersTypesBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.wage_rate_typesTableAdapter = new MeetUsers.MeetUsersDataSet3TableAdapters.wage_rate_typesTableAdapter();
            this.shopsTableAdapter = new MeetUsers.MeetUsersDataSet4TableAdapters.shopsTableAdapter();
            this.usersTableAdapter = new MeetUsers.MeetUsersDataSetTableAdapters.usersTableAdapter();
            this.wageRateTableAdapter = new MeetUsers.MeetUsersDataSetTableAdapters.wage_rateTableAdapter();
            this.menu2 = new MeetUsers.Menu();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersTypesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWageRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shopsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wageRateTypesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKwageRateusersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersTypesBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // save
            // 
            this.save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.Image = ((System.Drawing.Image)(resources.GetObject("save.Image")));
            this.save.Location = new System.Drawing.Point(1289, 0);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(32, 25);
            this.save.TabIndex = 1;
            this.save.UseVisualStyleBackColor = true;
            this.save.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeight = 40;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.duties,
            this.type,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7});
            this.dataGridView1.DataSource = this.bindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(0, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(769, 583);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.DefaultValuesNeeded += new System.Windows.Forms.DataGridViewRowEventHandler(this.dataGridView1_DefaultValuesNeeded);
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "id";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "name";
            this.dataGridViewTextBoxColumn2.HeaderText = "Имя";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "surname";
            this.dataGridViewTextBoxColumn3.HeaderText = "Фамилия";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "patronic";
            this.dataGridViewTextBoxColumn4.HeaderText = "Отчество";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // duties
            // 
            this.duties.DataPropertyName = "duties";
            this.duties.HeaderText = "Должность";
            this.duties.Name = "duties";
            // 
            // type
            // 
            this.type.DataPropertyName = "type";
            this.type.HeaderText = "Тип";
            this.type.Name = "type";
            this.type.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.type.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.type.Visible = false;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "card";
            this.dataGridViewTextBoxColumn5.HeaderText = "Карта";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "login";
            this.dataGridViewTextBoxColumn6.HeaderText = "Логин";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "password";
            this.dataGridViewTextBoxColumn7.HeaderText = "Пароль";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // bindingSource
            // 
            this.bindingSource.DataMember = "users";
            this.bindingSource.DataSource = this.meetUsersDataSet;
            // 
            // meetUsersDataSet
            // 
            this.meetUsersDataSet.DataSetName = "MeetUsersDataSet";
            this.meetUsersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usersTypesBindingSource
            // 
            this.usersTypesBindingSource.DataMember = "users types";
            this.usersTypesBindingSource.DataSource = this.meetUsersDataSet1;
            // 
            // meetUsersDataSet1
            // 
            this.meetUsersDataSet1.DataSetName = "MeetUsersDataSet1";
            this.meetUsersDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // users_typesTableAdapter
            // 
            this.users_typesTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewWageRate
            // 
            this.dataGridViewWageRate.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewWageRate.AutoGenerateColumns = false;
            this.dataGridViewWageRate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewWageRate.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.workeridDataGridViewTextBoxColumn,
            this.shopDataGridViewTextBoxColumn,
            this.typeDataGridViewTextBoxColumn,
            this.rateDataGridViewTextBoxColumn,
            this.datestartDataGridViewTextBoxColumn});
            this.dataGridViewWageRate.DataSource = this.fKwageRateusersBindingSource;
            this.dataGridViewWageRate.Location = new System.Drawing.Point(767, 25);
            this.dataGridViewWageRate.Name = "dataGridViewWageRate";
            this.dataGridViewWageRate.RowHeadersVisible = false;
            this.dataGridViewWageRate.Size = new System.Drawing.Size(554, 583);
            this.dataGridViewWageRate.TabIndex = 4;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // workeridDataGridViewTextBoxColumn
            // 
            this.workeridDataGridViewTextBoxColumn.DataPropertyName = "worker_id";
            this.workeridDataGridViewTextBoxColumn.HeaderText = "worker_id";
            this.workeridDataGridViewTextBoxColumn.Name = "workeridDataGridViewTextBoxColumn";
            this.workeridDataGridViewTextBoxColumn.Visible = false;
            // 
            // shopDataGridViewTextBoxColumn
            // 
            this.shopDataGridViewTextBoxColumn.DataPropertyName = "shop";
            this.shopDataGridViewTextBoxColumn.DataSource = this.shopsBindingSource;
            this.shopDataGridViewTextBoxColumn.DisplayMember = "name";
            this.shopDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.shopDataGridViewTextBoxColumn.HeaderText = "Магазин";
            this.shopDataGridViewTextBoxColumn.Name = "shopDataGridViewTextBoxColumn";
            this.shopDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.shopDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.shopDataGridViewTextBoxColumn.ValueMember = "id";
            // 
            // shopsBindingSource
            // 
            this.shopsBindingSource.DataMember = "shops";
            this.shopsBindingSource.DataSource = this.meetUsersDataSet4;
            // 
            // meetUsersDataSet4
            // 
            this.meetUsersDataSet4.DataSetName = "MeetUsersDataSet4";
            this.meetUsersDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // typeDataGridViewTextBoxColumn
            // 
            this.typeDataGridViewTextBoxColumn.DataPropertyName = "type";
            this.typeDataGridViewTextBoxColumn.DataSource = this.wageRateTypesBindingSource;
            this.typeDataGridViewTextBoxColumn.DisplayMember = "name";
            this.typeDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.typeDataGridViewTextBoxColumn.HeaderText = "Тип ставки";
            this.typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            this.typeDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.typeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.typeDataGridViewTextBoxColumn.ValueMember = "id";
            // 
            // wageRateTypesBindingSource
            // 
            this.wageRateTypesBindingSource.DataMember = "wage rate types";
            this.wageRateTypesBindingSource.DataSource = this.meetUsersDataSet3;
            // 
            // meetUsersDataSet3
            // 
            this.meetUsersDataSet3.DataSetName = "MeetUsersDataSet3";
            this.meetUsersDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rateDataGridViewTextBoxColumn
            // 
            this.rateDataGridViewTextBoxColumn.DataPropertyName = "rate";
            this.rateDataGridViewTextBoxColumn.HeaderText = "Ставка";
            this.rateDataGridViewTextBoxColumn.Name = "rateDataGridViewTextBoxColumn";
            // 
            // datestartDataGridViewTextBoxColumn
            // 
            this.datestartDataGridViewTextBoxColumn.DataPropertyName = "date_start";
            dataGridViewCellStyle5.NullValue = null;
            this.datestartDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.datestartDataGridViewTextBoxColumn.HeaderText = "Дата начала";
            this.datestartDataGridViewTextBoxColumn.Name = "datestartDataGridViewTextBoxColumn";
            // 
            // fKwageRateusersBindingSource
            // 
            this.fKwageRateusersBindingSource.DataMember = "FK_wage rate_users";
            this.fKwageRateusersBindingSource.DataSource = this.bindingSource;
            // 
            // usersTypesBindingSource1
            // 
            this.usersTypesBindingSource1.DataMember = "users types";
            this.usersTypesBindingSource1.DataSource = this.meetUsersDataSet1;
            // 
            // wage_rate_typesTableAdapter
            // 
            this.wage_rate_typesTableAdapter.ClearBeforeFill = true;
            // 
            // shopsTableAdapter
            // 
            this.shopsTableAdapter.ClearBeforeFill = true;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // wageRateTableAdapter
            // 
            this.wageRateTableAdapter.ClearBeforeFill = true;
            // 
            // menu2
            // 
            this.menu2.Dock = System.Windows.Forms.DockStyle.Top;
            this.menu2.Location = new System.Drawing.Point(0, 0);
            this.menu2.Name = "menu2";
            this.menu2.Size = new System.Drawing.Size(1321, 25);
            this.menu2.TabIndex = 0;
            // 
            // Users
            // 
            this.ClientSize = new System.Drawing.Size(1321, 607);
            this.Controls.Add(this.dataGridViewWageRate);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.save);
            this.Controls.Add(this.menu2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Users";
            this.Text = "Справочник пользователей";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Users_FormClosing);
            this.Load += new System.EventHandler(this.Users_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersTypesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWageRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shopsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wageRateTypesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meetUsersDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKwageRateusersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersTypesBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Menu menu2;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.DataGridView dataGridView1;
        private MeetUsersDataSet meetUsersDataSet;
        private System.Windows.Forms.BindingSource bindingSource;
        private MeetUsersDataSetTableAdapters.usersTableAdapter usersTableAdapter;
        private MeetUsersDataSet1 meetUsersDataSet1;
        private System.Windows.Forms.BindingSource usersTypesBindingSource;
        private MeetUsersDataSet1TableAdapters.users_typesTableAdapter users_typesTableAdapter;
        private System.Windows.Forms.DataGridView dataGridViewWageRate;
        private System.Windows.Forms.BindingSource fKwageRateusersBindingSource;
        private MeetUsersDataSetTableAdapters.wage_rateTableAdapter wageRateTableAdapter;
        private System.Windows.Forms.BindingSource usersTypesBindingSource1;
        private MeetUsersDataSet3 meetUsersDataSet3;
        private System.Windows.Forms.BindingSource wageRateTypesBindingSource;
        private MeetUsersDataSet3TableAdapters.wage_rate_typesTableAdapter wage_rate_typesTableAdapter;
        private MeetUsersDataSet4 meetUsersDataSet4;
        private System.Windows.Forms.BindingSource shopsBindingSource;
        private MeetUsersDataSet4TableAdapters.shopsTableAdapter shopsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn workeridDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn shopDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn typeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datestartDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn duties;
        private System.Windows.Forms.DataGridViewTextBoxColumn type;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    }
}