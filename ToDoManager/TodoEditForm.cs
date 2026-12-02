using System;
using System.Windows.Forms;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManager {
    /// <summary>
    /// ToDoアイテムの編集フォーム
    /// </summary>
    public partial class TodoEditForm : Form {
        #region フィールド・プロパティ
        /// <summary>
        /// 編集対象のToDoアイテムを取得
        /// </summary>
        public TodoItem Item { get; private set; }
        #endregion

        #region 初期化
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="vItem">編集対象のToDoアイテム</param>
        public TodoEditForm(TodoItem vItem) {
            InitializeComponent();
            PriorityHelper.SetupComboBox(FCmbPriority);

            Item = vItem;
            FTxtTitle.Text = vItem.Title;
            FTxtContent.Text = vItem.Content;
            FDtpDueDate.Value = vItem.DueDate == default(DateTime) ? DateTime.Now : vItem.DueDate;
            FCmbPriority.SelectedValue = vItem.Id <= 0 ? PriorityEnum.Medium : vItem.Priority;
            FChkDone.Checked = vItem.IsCompleted;
        }
        #endregion

        #region privateメソッド
        /// <summary>
        /// 入力内容をItemに反映しバリデーションする
        /// </summary>
        private void SaveItem() {
            var wTempItem = new TodoItem {
                Id = Item.Id,
                Title = FTxtTitle.Text,
                Content = FTxtContent.Text,
                DueDate = FDtpDueDate.Value,
                Priority = (PriorityEnum)FCmbPriority.SelectedValue,
                IsCompleted = FChkDone.Checked
            };
            try {
                TodoService.Validate(wTempItem);
            } catch (ArgumentException wEx) {
                MessageBox.Show(this, wEx.Message, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Item = wTempItem;

            DialogResult = DialogResult.OK;
            Close();
        }
        #endregion

        #region イベントハンドラ
        /// <summary>
        /// 保存ボタンがクリックされたときの処理
        /// </summary>
        private void FBtnSave_Click(object sender, EventArgs e) => SaveItem();
        #endregion
    }
}
