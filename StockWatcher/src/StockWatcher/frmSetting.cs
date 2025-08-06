using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockWatcher
{
    public partial class frmSetting : Form
    {
        private readonly StockPreviewControl userControl;
private readonly List<string> stockList = new List<string>();
private readonly HttpClient httpClient = new HttpClient();
        
        public frmSetting(StockPreviewControl userControl)
        {
            InitializeComponent();
            this.userControl = userControl;
            // 初始化股票列表
stockList.AddRange(StockConfig.StockList);
        }

        private void LoadStockList()
        {
var list = stockList.Select(a => a.Substring(a.Length - 6)).ToList();
            this.textBoxStockList.Text = string.Join("\r\n", list);
        }

private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = this.textBoxSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                this.listBoxSuggestions.Visible = false;
                return;
            }

            // 获取联想结果
var suggestions = GetStockSuggestions(searchText);
            if (suggestions != null && suggestions.Count > 0)
            {
                this.listBoxSuggestions.DataSource = suggestions;
                this.listBoxSuggestions.Visible = true;
            }
            else
            {
                this.listBoxSuggestions.Visible = false;
            }
        }

private List<StockSuggestion> GetStockSuggestions(string keyword)
        {
            try
            {
                var api = $"http://suggest3.sinajs.cn/suggest/type=11,12,13,14,15&key={keyword}";
                var response = httpClient.GetStringAsync(api).Result;
                
                // 解析返回结果
                var match = Regex.Match(response, "var\\s+suggestvalue\\s*=\\s*\"(.*)\"");
                if (match.Success)
                {
                    var data = match.Groups[1].Value;
                    var items = data.Split(';');
                    var suggestions = new List<StockSuggestion>();
                    
                    foreach (var item in items)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            var fields = item.Split(',');
                            if (fields.Length >= 4)
                            {
                                var suggestion = new StockSuggestion
                                {
                                    Name = fields[0], // 名称
                                    Code = fields[2],  // 代码
                                    FullCode = fields[3] // 完整代码
                                };
                                suggestions.Add(suggestion);
                            }
                        }
                    }
                    
                    return suggestions;
                }
            }
            catch (Exception ex)
            {
                Util.Log($"获取股票联想结果出错：{keyword}", ex);
            }
            
            return new List<StockSuggestion>();
        }

        private void listBoxSuggestions_Click(object sender, EventArgs e)
        {
            if (this.listBoxSuggestions.SelectedItem is StockSuggestion selectedStock)
            {
                AddStockToList(selectedStock.FullCode);
                this.textBoxSearch.Text = "";
                this.listBoxSuggestions.Visible = false;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var input = this.textBoxSearch.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                Util.Alert("请输入股票代码或名称！");
                return;
            }

            // 如果输入的是6位数字代码，直接添加
            if (Regex.IsMatch(input, @"^\d{6}$"))
            {
                var stockCode = Util.ReturnFixStockCode(input);
                if (stockCode != null)
                {
                    AddStockToList(stockCode);
                    this.textBoxSearch.Text = "";
                    this.listBoxSuggestions.Visible = false;
                    return;
                }
            }

            // 否则尝试添加联想列表中选中的股票
            if (this.listBoxSuggestions.Visible && this.listBoxSuggestions.SelectedItem is StockSuggestion selectedStock)
            {
                AddStockToList(selectedStock.FullCode);
                this.textBoxSearch.Text = "";
                this.listBoxSuggestions.Visible = false;
            }
            else
            {
                Util.Alert("请输入有效的股票代码或从联想列表中选择！");
            }
        }

        private void AddStockToList(string stockCode)
        {
            // 检查是否已存在
            if (stockList.Contains(stockCode))
            {
                Util.Alert($"股票代码【{stockCode}】已存在！");
                return;
            }
            
            stockList.Add(stockCode);
            LoadStockList();
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            var selectedLine = this.textBoxStockList.SelectedText;
            if (string.IsNullOrEmpty(selectedLine))
            {
                Util.Alert("请在列表中选择要移除的股票！");
                return;
            }

var lines = this.textBoxStockList.Lines;
            var selectedIndex = this.textBoxStockList.GetLineFromCharIndex(this.textBoxStockList.SelectionStart);
            if (selectedIndex >= 0 && selectedIndex < lines.Length)
            {
                var selectedCode = lines[selectedIndex];
                var fixedCode = Util.ReturnFixStockCode(selectedCode);
                if (fixedCode != null && stockList.Contains(fixedCode))
                {
                    stockList.Remove(fixedCode);
                    LoadStockList();
                }
            }
        }

        private void frmSetting_Load(object sender, EventArgs e)
        {
            var defaultInterval = (StockConfig.RefreshInterval / 1000).ToString();
            this.comboBoxForRefresh.SelectedItem = defaultInterval;

            LoadStockList();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (this.comboBoxForRefresh.SelectedItem == null)
            {
                Util.Alert("请选择刷新间隔！");
                return;
            }
            var refreshInterval = int.Parse(this.comboBoxForRefresh.SelectedItem.ToString());
            var list = new List<string>();
            var stockCodes = this.textBoxStockList.Text.Trim();
            var arr = stockCodes.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in arr)
            {
                var _code = Util.ReturnFixStockCode(item);
                if (string.IsNullOrEmpty(_code))
                {
                    Util.Alert($"您输入的股票代码【{item}】不是正确的代码，请检查！");
                    return;
                }
                // 检查是否已存在
                if (list.Contains(_code))
                {
                    Util.Alert($"股票代码【{_code}】重复，请检查！");
                    return;
                }
                list.Add(_code);
            }
            StockConfig.RefreshInterval = refreshInterval;
            StockConfig.StockList = list;
            userControl.ResetTimer();
            Util.Alert("保存成功！");
            this.Close();
        }
    }

    public class StockSuggestion
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string FullCode { get; set; }

        public override string ToString()
        {
            return $"{Code} - {Name}";
        }
    }
}
