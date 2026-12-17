using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassByDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(textBoxOriginalValue.Text, out inputValue))
            {
                int modifiedValue = ModifyValue(inputValue);
                labelOutputValue.Text = $"修改過後的值：{modifiedValue}";
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private int ModifyValue(int inputValue)
        {
            // 在此處實現修改值的邏輯
            int result = inputValue * 10; // 範例：將值乘以 10
            labelModifiedValue.Text = inputValue.ToString();
            labelModifyingValueContent.Text = result.ToString();
            return result;
        }

        private void labelModifiedValue_Click(object sender, EventArgs e)
        {

        }
    }
}
