using System;
using System.Net; // 引入舊版最基礎的網路工具
using System.Windows.Forms;

namespace LifePathCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 留空的事件防止報錯
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }

        /// <summary>
        /// 點擊分析按鈕 (拿掉 async，回歸最傳統的按鈕事件)
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 取得生日
            DateTime 出生日期 = dateTimePicker1.Value;

            // 2. 計算生命靈數與星座
            int 靈數結果 = 計算生命靈數遞迴(出生日期.Year, 出生日期.Month, 出生日期.Day);
            string 星座結果 = 取得星座(出生日期.Month, 出生日期.Day);

            // 3. 顯示基本星座結果
            label2.Text = $"你的星座是：{星座結果}";

            // 4. 用超簡單的字串方法去抓外部網站內容
            string 網頁說明文字 = 抓取網頁文字純字串處理(靈數結果);

            // 5. 顯示最後結果
            label3.Text = $"你的生命靈數 {靈數結果}：\n\n{網頁說明文字}";
        }

        /// <summary>
        /// 用最基礎的 IndexOf 和 Substring 來撈網頁資料
        /// </summary>
        private string 抓取網頁文字純字串處理(int 靈數)
        {
            try
            {
                string 網址 = "http://www.twwiki.com/wiki/%E7%94%9F%E5%91%BD%E9%9D%81%E6%95%B8";

                // 使用 .NET 內建最老的 WebClient，不需要管執行緒或非同步
                using (WebClient 瀏覽器 = new WebClient())
                {
                    // 設定編碼，避免抓下來的中文字變成亂碼
                    瀏覽器.Encoding = System.Text.Encoding.UTF8;
                    瀏覽器.Headers.Add("user-agent", "Mozilla/5.0");

                    // 下載整頁 HTML 變成一個巨大的字串
                    string 整頁網頁 = 瀏覽器.DownloadString(網址);

                    // 建立我們要找的關鍵字，例如 "1號人"
                    string 關鍵字 = 靈數 + "號人";

                    // 🔍 找看看關鍵字在整頁網頁的第幾個字
                    int 關鍵字位置 = 整頁網頁.IndexOf(關鍵字);

                    if (關鍵字位置 != -1)
                    {
                        // 找到了！從關鍵字的位置開始，往後切 150 個字（大約一小段評論長度）
                        string 粗切段落 = 整頁網頁.Substring(關鍵字位置, 150);

                        // 把殘留的 HTML 標籤（如 <p> 或 <br>）用最簡單的取代抹掉
                        粗切段落 = 粗切段落.Replace("<p>", "").Replace("</p>", "").Replace("<br>", "");

                        return 粗切段落 + "...(展開更多請看原網址)";
                    }
                    else
                    {
                        return "已經連上網站，但沒找到該靈數的精準段落。";
                    }
                }
            }
            catch (Exception 錯誤)
            {
                return "網路連線失敗，請檢查網路。錯誤訊息：" + 錯誤.Message;
            }
        }

        #region 核心演算法 (生命靈數遞迴與星座判斷)

        private int 計算生命靈數遞迴(int 年, int 月, int 日)
        {
            string 數字字串 = 年.ToString() + 月.ToString() + 日.ToString();
            int 加總 = 0;
            foreach (char 數字字元 in 數字字串)
            {
                if (char.IsDigit(數字字元))
                {
                    加總 += 數字字元 - '0';
                }
            }
            return 拆解數字直到個位數(加總);
        }

        private int 拆解數字直到個位數(int 數字)
        {
            if (數字 < 10) return 數字;

            int 暫存加總 = 0;
            while (數字 > 0)
            {
                暫存加總 += 數字 % 10;
                數字 /= 10;
            }
            return 拆解數字直到個位數(暫存加總);
        }

        private string 取得星座(int 月, int 日)
        {
            int[] 分界日 = { 0, 20, 19, 21, 20, 21, 22, 23, 23, 23, 24, 22, 22 };
            string[] 星座名稱 = { "摩羯座", "水瓶座", "雙魚座", "白羊座", "金牛座", "雙子座", "巨蟹座", "獅子座", "處女座", "天秤座", "天蠍座", "射手座", "摩羯座" };
            return 日 < 分界日[月] ? 星座名稱[月 - 1] : 星座名稱[月];
        }

        #endregion
    }
}