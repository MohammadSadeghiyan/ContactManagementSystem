namespace ContactManagementSystem.App.AddOrEditContact
{
    partial class ListOfEditableContacts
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
            this.dgvContacts = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnNewContact = new System.Windows.Forms.ToolStripButton();
            this.btnEditContact = new System.Windows.Forms.ToolStripButton();
            this.btnDeleteContact = new System.Windows.Forms.ToolStripButton();
            this.btnRefreshContact = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.txtSearchContact = new System.Windows.Forms.ToolStripTextBox();
            this.contactManagementSystem_DBDataSet = new ContactManagementSystem.App.ContactManagementSystem_DBDataSet();
            this.contactDataBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.contact_DataTableAdapter = new ContactManagementSystem.App.ContactManagementSystem_DBDataSetTableAdapters.Contact_DataTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contactManagementSystem_DBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.contactDataBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvContacts
            // 
            this.dgvContacts.AllowUserToAddRows = false;
            this.dgvContacts.AllowUserToDeleteRows = false;
            this.dgvContacts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContacts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContacts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dgvContacts.Location = new System.Drawing.Point(0, 50);
            this.dgvContacts.Name = "dgvContacts";
            this.dgvContacts.ReadOnly = true;
            this.dgvContacts.RowHeadersWidth = 51;
            this.dgvContacts.RowTemplate.Height = 24;
            this.dgvContacts.Size = new System.Drawing.Size(768, 366);
            this.dgvContacts.TabIndex = 0;
            this.dgvContacts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContacts_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "ID";
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Visible = false;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Name";
            this.Column2.HeaderText = "نام";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Family";
            this.Column3.HeaderText = "نام خانوادگی";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Phone_Number";
            this.Column4.HeaderText = "تلفن همراه";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "Email";
            this.Column5.HeaderText = "ایمیل";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNewContact,
            this.btnEditContact,
            this.btnDeleteContact,
            this.btnRefreshContact,
            this.toolStripLabel1,
            this.txtSearchContact});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip1.Size = new System.Drawing.Size(780, 47);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnNewContact
            // 
            this.btnNewContact.Image = global::ContactManagementSystem.App.Properties.Resources._1371475973_document_edit;
            this.btnNewContact.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNewContact.Name = "btnNewContact";
            this.btnNewContact.Size = new System.Drawing.Size(89, 44);
            this.btnNewContact.Text = "شخص جدید";
            this.btnNewContact.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnNewContact.Click += new System.EventHandler(this.btnNewContact_Click);
            // 
            // btnEditContact
            // 
            this.btnEditContact.Image = global::ContactManagementSystem.App.Properties.Resources._1371475930_filenew;
            this.btnEditContact.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnEditContact.Name = "btnEditContact";
            this.btnEditContact.Size = new System.Drawing.Size(105, 44);
            this.btnEditContact.Text = "ویرایش شخص";
            this.btnEditContact.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnEditContact.Click += new System.EventHandler(this.btnEditContact_Click);
            // 
            // btnDeleteContact
            // 
            this.btnDeleteContact.Image = global::ContactManagementSystem.App.Properties.Resources._1371476007_Close_Box_Red;
            this.btnDeleteContact.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDeleteContact.Name = "btnDeleteContact";
            this.btnDeleteContact.Size = new System.Drawing.Size(91, 44);
            this.btnDeleteContact.Text = "حذف شخص";
            this.btnDeleteContact.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnDeleteContact.Click += new System.EventHandler(this.btnDeleteContact_Click);
            // 
            // btnRefreshContact
            // 
            this.btnRefreshContact.Image = global::ContactManagementSystem.App.Properties.Resources._1371476342_Refresh;
            this.btnRefreshContact.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRefreshContact.Name = "btnRefreshContact";
            this.btnRefreshContact.Size = new System.Drawing.Size(76, 44);
            this.btnRefreshContact.Text = "بروزرسانی";
            this.btnRefreshContact.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnRefreshContact.Click += new System.EventHandler(this.btnRefreshContact_Click);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(56, 44);
            this.toolStripLabel1.Text = "جستجو:";
            // 
            // txtSearchContact
            // 
            this.txtSearchContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchContact.Name = "txtSearchContact";
            this.txtSearchContact.Size = new System.Drawing.Size(100, 47);
            this.txtSearchContact.TextChanged += new System.EventHandler(this.txtSearchContact_TextChanged);
            // 
            // contactManagementSystem_DBDataSet
            // 
            this.contactManagementSystem_DBDataSet.DataSetName = "ContactManagementSystem_DBDataSet";
            this.contactManagementSystem_DBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // contactDataBindingSource
            // 
            this.contactDataBindingSource.DataMember = "Contact_Data";
            this.contactDataBindingSource.DataSource = this.contactManagementSystem_DBDataSet;
            // 
            // contact_DataTableAdapter
            // 
            this.contact_DataTableAdapter.ClearBeforeFill = true;
            // 
            // ListOfEditableContacts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 416);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.dgvContacts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "ListOfEditableContacts";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmListOfEditableContacts";
            this.Load += new System.EventHandler(this.frmListOfEditableContacts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contactManagementSystem_DBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.contactDataBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvContacts;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnNewContact;
        private System.Windows.Forms.ToolStripButton btnEditContact;
        private System.Windows.Forms.ToolStripButton btnDeleteContact;
        private System.Windows.Forms.ToolStripButton btnRefreshContact;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripTextBox txtSearchContact;
        private ContactManagementSystem_DBDataSet contactManagementSystem_DBDataSet;
        private System.Windows.Forms.BindingSource contactDataBindingSource;
        private ContactManagementSystem_DBDataSetTableAdapters.Contact_DataTableAdapter contact_DataTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}