using System;
using System.Drawing; // 用於豐富的顏色與字體設定
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Media; // 用於音效

namespace FocusBrowserApp
{
    public partial class Form1 : Form
    {
        // --- 宣告介面元件 ---
        private WebView2 webView;
        private Button btnBack;
        private Button btnForward;
        private Button btnRefresh;
        private Button btnStop;
        private Button btnGo;
        private TextBox txtAddress;
        private Panel topPanel; // 頂部工具列背景板

        // 首頁設定
        string m_homePage = "https://www.google.com";

        // --- 賽博朋克配色定義 ---
        // 深色背景
        Color cyberDarkBg = Color.FromArgb(20, 20, 30);
        Color cyberPanelBg = Color.FromArgb(35, 35, 50);
        // 霓虹強調色
        Color neonOrange = Color.FromArgb(255, 165, 0);  // 橘黃色 (行動)
        Color neonPurple = Color.FromArgb(180, 60, 250); // 紫色 (導航)
        Color neonRed = Color.FromArgb(255, 50, 80);     // 紅色 (停止)
        Color neonTextDark = Color.FromArgb(10, 10, 20); // 深色文字(用於亮按鈕上)
        Color neonTextLight = Color.Cyan;                // 亮色文字(用於輸入框)

        public Form1()
        {
            InitializeComponent();

            // 1. 建構賽博朋克風格介面
            BuildCyberpunkInterface();

            // 2. 初始化瀏覽器
            InitializeBrowser();
        }

        // --- 自動畫出 ZZZ/賽博朋克介面的魔法區 ---
        private void BuildCyberpunkInterface()
        {
            this.Size = new Size(1366, 850); // 設定較寬的視窗
            this.Text = "Astra Browser // Z-Cyber Edition";
            this.BackColor = cyberDarkBg; // 整體視窗深色背景
            this.ForeColor = Color.White; // 預設文字白色

            // 建立頂部工具列面板 (讓按鈕有個底座)
            topPanel = new Panel();
            topPanel.Height = 80; // 加高工具列
            topPanel.Dock = DockStyle.Top;
            topPanel.BackColor = cyberPanelBg;
            topPanel.Padding = new Padding(15);
            this.Controls.Add(topPanel);

            int currentX = 15; // 用來計算按鈕位置的變數
            int btnHeight = 50; // 統一按鈕高度，更高大

            // 1. [上一頁 <] (紫色系)
            btnBack = CreateCyberButton("< Prev", currentX, 15, 90, btnHeight, neonPurple, Color.White);
            btnBack.Click += (s, e) => { if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoBack) webView.CoreWebView2.GoBack(); };
            topPanel.Controls.Add(btnBack);
            currentX += 100; // 向右移動

            // 2. [下一頁 >] (紫色系)
            btnForward = CreateCyberButton("Next >", currentX, 15, 90, btnHeight, neonPurple, Color.White);
            btnForward.Click += (s, e) => { if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoForward) webView.CoreWebView2.GoForward(); };
            topPanel.Controls.Add(btnForward);
            currentX += 100;

            // 3. [刷新 ⟳] (紫色系，寬度加寬確保文字顯示)
            btnRefresh = CreateCyberButton("Refresh ⟳", currentX, 15, 110, btnHeight, neonPurple, Color.White);
            btnRefresh.Click += (s, e) => { if (webView.CoreWebView2 != null) webView.CoreWebView2.Reload(); };
            topPanel.Controls.Add(btnRefresh);
            currentX += 120;

            // 4. [停止 Stop] (紅色系，教授要求)
            btnStop = CreateCyberButton("■ STOP", currentX, 15, 100, btnHeight, neonRed, Color.White);
            btnStop.Click += (s, e) => { if (webView.CoreWebView2 != null) webView.CoreWebView2.Stop(); };
            topPanel.Controls.Add(btnStop);
            currentX += 110;

            // 5. [Go 按鈕] (橘黃色系，最顯眼，放在最右邊)
            // 計算位置讓它靠右對齊
            int goBtnWidth = 100;
            btnGo = CreateCyberButton("► GO!", this.ClientSize.Width - goBtnWidth - 30, 15, goBtnWidth, btnHeight, neonOrange, neonTextDark);
            btnGo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGo.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold); // Go 按鈕字體特大
            btnGo.Click += BtnGo_Click;
            topPanel.Controls.Add(btnGo);

            // 6. [網址列] (深底亮字，更有科技感)
            txtAddress = new TextBox();
            txtAddress.Location = new Point(currentX + 10, 20); // 放在 Stop 按鈕右邊
            // 計算寬度：總寬 - 左邊按鈕群 - 右邊Go按鈕 - 間距
            txtAddress.Width = (this.ClientSize.Width - goBtnWidth - 30) - (currentX + 20);
            txtAddress.Height = 45; // 雖設定但 TextBox 高度主要由字體決定
            txtAddress.Font = new Font("Segoe UI Semibold", 16F); // 加大字體
            txtAddress.BackColor = Color.FromArgb(10, 10, 20); // 極深色背景
            txtAddress.ForeColor = neonTextLight;          // 亮青色文字
            txtAddress.BorderStyle = BorderStyle.FixedSingle; // 單線邊框
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.KeyDown += TxtAddress_KeyDown;
            topPanel.Controls.Add(txtAddress);

            // 7. [瀏覽器本體]
            webView = new WebView2();
            webView.Location = new Point(0, 80); // 放在工具列下方
            webView.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 80);
            webView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 設定瀏覽器背景為深色，避免載入時閃白光
            webView.DefaultBackgroundColor = Color.FromArgb(20, 20, 30);
            this.Controls.Add(webView);
        }

        // --- 輔助方法：快速建立賽博朋克風格按鈕 ---
        private Button CreateCyberButton(string text, int x, int y, int w, int h, Color bgColor, Color foreColor)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h); // 確保寬度足夠

            // 賽博朋克樣式設定
            btn.FlatStyle = FlatStyle.Flat; // 扁平化
            btn.BackColor = bgColor;        // 背景色
            btn.ForeColor = foreColor;      // 文字色
            btn.FlatAppearance.BorderSize = 3; // 粗邊框
            btn.FlatAppearance.BorderColor = ControlPaint.Light(bgColor); // 邊框比背景亮一點，製造發光感

            // 使用粗曠的字體
            btn.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private async void InitializeBrowser()
        {
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.Navigate(m_homePage);
        }

        // --- Go 按鈕功能 ---
        private void BtnGo_Click(object sender, EventArgs e)
        {
            // 播放音效
            try
            {
                SoundPlayer player = new SoundPlayer(Properties.Resources.applause);
                player.Play();
            }
            catch { }

            // 網址處理與導航
            string url = txtAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                // 使用更有科技感的 MessageBox 標題
                MessageBox.Show(">> Target URL required. Input coordinates initiated.", "SYSTEM // NAV_ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
            }

            txtAddress.Text = url;

            if (webView.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate(url);
            }
        }

        // Enter 鍵支援
        private void TxtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnGo_Click(this, new EventArgs());
                e.SuppressKeyPress = true;
            }
        }
    }
}