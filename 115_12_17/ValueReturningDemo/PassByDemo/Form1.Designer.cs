namespace PassByDemo
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelOriginalValue;
        private System.Windows.Forms.Label labelModifiedValue;
        private System.Windows.Forms.TextBox textBoxOriginalValue;
        private System.Windows.Forms.Label labelOutputValue;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Label labelModifyingValue;
        private System.Windows.Forms.Label labelModifyingValueContent;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.labelOriginalValue = new System.Windows.Forms.Label();
            this.labelModifiedValue = new System.Windows.Forms.Label();
            this.textBoxOriginalValue = new System.Windows.Forms.TextBox();
            this.labelOutputValue = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.labelModifyingValue = new System.Windows.Forms.Label();
            this.labelModifyingValueContent = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelOriginalValue
            // 
            this.labelOriginalValue.AutoSize = true;
            this.labelOriginalValue.Location = new System.Drawing.Point(40, 45);
            this.labelOriginalValue.Name = "labelOriginalValue";
            this.labelOriginalValue.Size = new System.Drawing.Size(98, 18);
            this.labelOriginalValue.TabIndex = 0;
            this.labelOriginalValue.Text = "原本的值：";
            // 
            // labelModifiedValue
            // 
            this.labelModifiedValue.AutoSize = true;
            this.labelModifiedValue.Location = new System.Drawing.Point(40, 95);
            this.labelModifiedValue.Name = "labelModifiedValue";
            this.labelModifiedValue.Size = new System.Drawing.Size(134, 18);
            this.labelModifiedValue.TabIndex = 1;
            this.labelModifiedValue.Text = "修改過後的值：";
            this.labelModifiedValue.Click += new System.EventHandler(this.labelModifiedValue_Click);
            // 
            // textBoxOriginalValue
            // 
            this.textBoxOriginalValue.Location = new System.Drawing.Point(160, 40);
            this.textBoxOriginalValue.Name = "textBoxOriginalValue";
            this.textBoxOriginalValue.Size = new System.Drawing.Size(250, 29);
            this.textBoxOriginalValue.TabIndex = 2;
            // 
            // labelOutputValue
            // 
            this.labelOutputValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelOutputValue.Location = new System.Drawing.Point(160, 90);
            this.labelOutputValue.Name = "labelOutputValue";
            this.labelOutputValue.Size = new System.Drawing.Size(250, 22);
            this.labelOutputValue.TabIndex = 3;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(160, 180);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(90, 30);
            this.buttonStart.TabIndex = 4;
            this.buttonStart.Text = "開始";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // labelModifyingValue
            // 
            this.labelModifyingValue.AutoSize = true;
            this.labelModifyingValue.Location = new System.Drawing.Point(40, 135);
            this.labelModifyingValue.Name = "labelModifyingValue";
            this.labelModifyingValue.Size = new System.Drawing.Size(98, 18);
            this.labelModifyingValue.TabIndex = 5;
            this.labelModifyingValue.Text = "修改中的值";
            // 
            // labelModifyingValueContent
            // 
            this.labelModifyingValueContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelModifyingValueContent.Location = new System.Drawing.Point(160, 130);
            this.labelModifyingValueContent.Name = "labelModifyingValueContent";
            this.labelModifyingValueContent.Size = new System.Drawing.Size(250, 22);
            this.labelModifyingValueContent.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 260);
            this.Controls.Add(this.labelModifyingValueContent);
            this.Controls.Add(this.labelModifyingValue);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.labelOutputValue);
            this.Controls.Add(this.textBoxOriginalValue);
            this.Controls.Add(this.labelModifiedValue);
            this.Controls.Add(this.labelOriginalValue);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pass By Demo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

