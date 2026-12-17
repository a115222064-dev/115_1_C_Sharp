using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 設定退休金提撥比例為 5%。
        private const decimal CONTRIB_RATE = 0.05m;

        // 建立表單並初始化所有控制項。
        public Form1()
        {
            InitializeComponent();
        }

        // 按下計算按鈕時執行計算功能。
        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m , bonus = 0m;
            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution = CalculateContribution(grossPay, bonus);

                contributionLabel.Text = contribution.ToString("C");
            }
            
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
            bool isValid = true;
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if(decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金格式錯誤。");
                }
            }
            else
            { 
                isValid = false;
                MessageBox.Show("總薪資格式錯誤。");
                clearInterface();
            }

            return isValid;
        }

        private decimal CalculateContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }

        private void clearInterface()
        {
            grossPayTextBox.Clear();
            bonusTextBox.Clear();
            contributionLabel.Text = string.Empty;

            grossPayTextBox.Focus();
        }

        // 按下離開按鈕時關閉表單。
        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
