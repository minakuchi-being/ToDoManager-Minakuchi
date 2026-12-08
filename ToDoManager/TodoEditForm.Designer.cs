namespace ToDoManager
{
    partial class TodoEditForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // コントロール宣言（F接頭辞＋パスカル型）
        private System.Windows.Forms.Button FBtnSave;
        private System.Windows.Forms.CheckBox FChkDone;
        private System.Windows.Forms.ComboBox FCmbPriority;
        private System.Windows.Forms.DateTimePicker FDtpDueDate;
        private System.Windows.Forms.Label FLblEditContent;
        private System.Windows.Forms.Label FLblEditDueDate;
        private System.Windows.Forms.Label FLblEditPriority;
        private System.Windows.Forms.Label FLblEditTitle;
        private System.Windows.Forms.TextBox FTxtTitle;
        private System.Windows.Forms.TextBox FTxtContent;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.FTxtTitle = new System.Windows.Forms.TextBox();
            this.FTxtContent = new System.Windows.Forms.TextBox();
            this.FDtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.FChkDone = new System.Windows.Forms.CheckBox();
            this.FBtnSave = new System.Windows.Forms.Button();
            this.FLblEditTitle = new System.Windows.Forms.Label();
            this.FLblEditContent = new System.Windows.Forms.Label();
            this.FCmbPriority = new System.Windows.Forms.ComboBox();
            this.FLblEditPriority = new System.Windows.Forms.Label();
            this.FLblEditDueDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // FTxtTitle
            // 
            this.FTxtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FTxtTitle.Location = new System.Drawing.Point(20, 32);
            this.FTxtTitle.Name = "FTxtTitle";
            this.FTxtTitle.Size = new System.Drawing.Size(200, 19);
            this.FTxtTitle.TabIndex = 1;
            // 
            // FTxtContent
            // 
            this.FTxtContent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FTxtContent.Location = new System.Drawing.Point(20, 84);
            this.FTxtContent.Multiline = true;
            this.FTxtContent.Name = "FTxtContent";
            this.FTxtContent.Size = new System.Drawing.Size(200, 60);
            this.FTxtContent.TabIndex = 3;
            // 
            // FDtpDueDate
            // 
            this.FDtpDueDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FDtpDueDate.Location = new System.Drawing.Point(20, 179);
            this.FDtpDueDate.Name = "FDtpDueDate";
            this.FDtpDueDate.Size = new System.Drawing.Size(200, 19);
            this.FDtpDueDate.TabIndex = 5;
            // 
            // FChkDone
            // 
            this.FChkDone.Location = new System.Drawing.Point(20, 271);
            this.FChkDone.Name = "FChkDone";
            this.FChkDone.Size = new System.Drawing.Size(80, 19);
            this.FChkDone.TabIndex = 8;
            this.FChkDone.Text = "完了(&F)";
            // 
            // FBtnSave
            // 
            this.FBtnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.FBtnSave.Location = new System.Drawing.Point(20, 302);
            this.FBtnSave.Name = "FBtnSave";
            this.FBtnSave.Size = new System.Drawing.Size(56, 30);
            this.FBtnSave.TabIndex = 9;
            this.FBtnSave.Text = "保存(&S)";
            this.FBtnSave.UseVisualStyleBackColor = true;
            this.FBtnSave.Click += new System.EventHandler(this.FBtnSave_Click);
            // 
            // FLblEditTitle
            // 
            this.FLblEditTitle.AutoSize = true;
            this.FLblEditTitle.Location = new System.Drawing.Point(17, 17);
            this.FLblEditTitle.Name = "FLblEditTitle";
            this.FLblEditTitle.Size = new System.Drawing.Size(40, 12);
            this.FLblEditTitle.TabIndex = 0;
            this.FLblEditTitle.Text = "タイトル";
            // 
            // FLblEditContent
            // 
            this.FLblEditContent.AutoSize = true;
            this.FLblEditContent.Location = new System.Drawing.Point(17, 69);
            this.FLblEditContent.Name = "FLblEditContent";
            this.FLblEditContent.Size = new System.Drawing.Size(29, 12);
            this.FLblEditContent.TabIndex = 2;
            this.FLblEditContent.Text = "内容";
            // 
            // FCmbPriority
            // 
            this.FCmbPriority.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FCmbPriority.FormattingEnabled = true;
            this.FCmbPriority.Location = new System.Drawing.Point(20, 234);
            this.FCmbPriority.Name = "FCmbPriority";
            this.FCmbPriority.Size = new System.Drawing.Size(200, 20);
            this.FCmbPriority.TabIndex = 7;
            // 
            // FLblEditPriority
            // 
            this.FLblEditPriority.AutoSize = true;
            this.FLblEditPriority.Location = new System.Drawing.Point(17, 219);
            this.FLblEditPriority.Name = "FLblEditPriority";
            this.FLblEditPriority.Size = new System.Drawing.Size(41, 12);
            this.FLblEditPriority.TabIndex = 6;
            this.FLblEditPriority.Text = "優先度";
            // 
            // FLblEditDueDate
            // 
            this.FLblEditDueDate.AutoSize = true;
            this.FLblEditDueDate.Location = new System.Drawing.Point(17, 164);
            this.FLblEditDueDate.Name = "FLblEditDueDate";
            this.FLblEditDueDate.Size = new System.Drawing.Size(41, 12);
            this.FLblEditDueDate.TabIndex = 4;
            this.FLblEditDueDate.Text = "期限日";
            // 
            // TodoEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(244, 341);
            this.Controls.Add(this.FLblEditDueDate);
            this.Controls.Add(this.FLblEditPriority);
            this.Controls.Add(this.FCmbPriority);
            this.Controls.Add(this.FLblEditContent);
            this.Controls.Add(this.FLblEditTitle);
            this.Controls.Add(this.FTxtTitle);
            this.Controls.Add(this.FTxtContent);
            this.Controls.Add(this.FDtpDueDate);
            this.Controls.Add(this.FChkDone);
            this.Controls.Add(this.FBtnSave);
            this.MinimumSize = new System.Drawing.Size(260, 380);
            this.Name = "TodoEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ToDo編集";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}