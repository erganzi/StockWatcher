
namespace StockWatcher
{
    partial class frmSetting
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
            this.labelForRefresh = new System.Windows.Forms.Label();
            this.comboBoxForRefresh = new System.Windows.Forms.ComboBox();
            this.labelForList = new System.Windows.Forms.Label();
            this.textBoxStockList = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelForSearch = new System.Windows.Forms.Label();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.listBoxSuggestions = new System.Windows.Forms.ListBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonRemove = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelForRefresh
            // 
            this.labelForRefresh.AutoSize = true;
            this.labelForRefresh.Location = new System.Drawing.Point(12, 18);
            this.labelForRefresh.Name = "labelForRefresh";
            this.labelForRefresh.Size = new System.Drawing.Size(127, 15);
            this.labelForRefresh.TabIndex = 3;
            this.labelForRefresh.Text = "刷新间隔（秒）：";
            // 
            // comboBoxForRefresh
            // 
            this.comboBoxForRefresh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxForRefresh.Items.AddRange(new object[] {
            "3",
            "5",
            "8",
            "10",
            "15"});
            this.comboBoxForRefresh.Location = new System.Drawing.Point(145, 15);
            this.comboBoxForRefresh.Name = "comboBoxForRefresh";
            this.comboBoxForRefresh.Size = new System.Drawing.Size(151, 23);
            this.comboBoxForRefresh.TabIndex = 4;
            // 
            // labelForList
            // 
            this.labelForList.AutoSize = true;
            this.labelForList.Location = new System.Drawing.Point(12, 108);
            this.labelForList.Name = "labelForList";
            this.labelForList.Size = new System.Drawing.Size(172, 15);
            this.labelForList.TabIndex = 5;
            this.labelForList.Text = "监控列表（一行一个）：";
            // 
            // textBoxStockList
            // 
            this.textBoxStockList.Location = new System.Drawing.Point(15, 129);
            this.textBoxStockList.Multiline = true;
            this.textBoxStockList.Name = "textBoxStockList";
            this.textBoxStockList.Size = new System.Drawing.Size(281, 168);
            this.textBoxStockList.TabIndex = 6;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(183, 304);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(113, 37);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "保存设置";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // labelForSearch
            // 
            this.labelForSearch.AutoSize = true;
            this.labelForSearch.Location = new System.Drawing.Point(12, 58);
            this.labelForSearch.Name = "labelForSearch";
            this.labelForSearch.Size = new System.Drawing.Size(82, 15);
            this.labelForSearch.TabIndex = 8;
            this.labelForSearch.Text = "搜索股票：";
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(100, 55);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(120, 25);
            this.textBoxSearch.TabIndex = 9;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // listBoxSuggestions
            // 
            this.listBoxSuggestions.FormattingEnabled = true;
            this.listBoxSuggestions.ItemHeight = 15;
            this.listBoxSuggestions.Location = new System.Drawing.Point(15, 86);
            this.listBoxSuggestions.Name = "listBoxSuggestions";
            this.listBoxSuggestions.Size = new System.Drawing.Size(230, 19);
            this.listBoxSuggestions.TabIndex = 10;
            this.listBoxSuggestions.Visible = false;
            this.listBoxSuggestions.Click += new System.EventHandler(this.listBoxSuggestions_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(226, 55);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(70, 25);
            this.buttonAdd.TabIndex = 11;
            this.buttonAdd.Text = "添加";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonRemove
            // 
            this.buttonRemove.Location = new System.Drawing.Point(15, 304);
            this.buttonRemove.Name = "buttonRemove";
            this.buttonRemove.Size = new System.Drawing.Size(113, 37);
            this.buttonRemove.TabIndex = 12;
            this.buttonRemove.Text = "移除选中";
            this.buttonRemove.UseVisualStyleBackColor = true;
            this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
            // 
            // frmSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(308, 353);
            this.Controls.Add(this.buttonRemove);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.listBoxSuggestions);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.labelForSearch);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxStockList);
            this.Controls.Add(this.labelForList);
            this.Controls.Add(this.comboBoxForRefresh);
            this.Controls.Add(this.labelForRefresh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "设置";
            this.Load += new System.EventHandler(this.frmSetting_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelForRefresh;
        private System.Windows.Forms.ComboBox comboBoxForRefresh;
        private System.Windows.Forms.Label labelForList;
        private System.Windows.Forms.TextBox textBoxStockList;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelForSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.ListBox listBoxSuggestions;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonRemove;
    }
}
