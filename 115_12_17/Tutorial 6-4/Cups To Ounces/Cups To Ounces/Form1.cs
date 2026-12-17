using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立表單並初始化所有控制項。
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            // 按下換算按鈕後，執行杯數轉換功能。
            double cups; // 儲存使用者輸入的杯數。

            if (double.TryParse(cupsTextBox.Text, out cups))
            {
               double ounces = Cups_To_Ounces(cups);

                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                // 如果輸入無效，顯示錯誤訊息。
                MessageBox.Show("請輸入有效的數字。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double Cups_To_Ounces(double cups)
        {
            // 將杯數轉換為液量盎司。
            return cups * 8.0;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

        private void outputDescriptionLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
