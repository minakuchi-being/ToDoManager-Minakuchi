using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManager {
    /// <summary>
    /// メインのToDo管理フォーム
    /// </summary>
    public partial class MainForm : Form {
        #region フィールド・初期化
        private readonly TodoService FService = new TodoService();
        private const int C_UnselectedId = -1;
        private const string C_FileDialogFilter = "すべての ToDo ファイル (*.xml;*.json)|*.xml;*.json|XML ファイル (*.xml)|*.xml|JSON ファイル (*.json)|*.json";

        private string FCurrentFilePath;

        public MainForm() {
            InitializeComponent();
            PriorityHelper.SetupComboBox(FCmbPriority);
            SetFieldsReadOnly();
            UpdateView(C_UnselectedId);
        }
        #endregion

        #region UI操作
        /// <summary>
        /// 右側フィールドを読み取り専用にし、タブストップを無効にする
        /// </summary>
        private void SetFieldsReadOnly() {
            FTxtTitle.ReadOnly = true;
            FTxtContent.ReadOnly = true;
            FDtpDueDate.Enabled = false;
            FCmbPriority.Enabled = false;
            FChkDone.Enabled = false;

            FTxtTitle.TabStop = false;
            FTxtContent.TabStop = false;
            // .Enabled = false のコントロールは自動でスキップされる
        }

        /// <summary>
        /// メイン画面全体を更新
        /// </summary>
        /// <param name="vSelectId">更新後に選択状態にするToDoアイテムのID</param>
        private void UpdateView(int vSelectId) {
            var wItems = FService.GetItems(FTxtSearch.Text).ToList();
            UpdateList(wItems);

            TodoItem wSelectedItem = vSelectId != C_UnselectedId
                ? wItems.FirstOrDefault(x => x.Id == vSelectId)
                : null;
            FLstItems.SelectedItem = wSelectedItem;

            UpdateFields(wSelectedItem);
        }

        /// <summary>
        /// Todoリストを更新
        /// </summary>
        /// <param name="vItems">更新するアイテム一覧</param>
        private void UpdateList(IEnumerable<TodoItem> vItems) {
            FLstItems.Items.Clear();
            foreach (var wItem in vItems) FLstItems.Items.Add(wItem);
        }

        /// <summary>
        /// 右側フィールドの更新
        /// </summary>
        /// <param name="vItem">表示するTodoアイテム。nullなら初期表示</param>
        private void UpdateFields(TodoItem vItem) {
            if (vItem == null) {
                FTxtTitle.Text = string.Empty;
                FTxtContent.Text = string.Empty;
                FDtpDueDate.Value = DateTime.Today;
                FCmbPriority.SelectedIndex = -1;
                FChkDone.Checked = false;
                return;
            }
            FTxtTitle.Text = vItem.Title;
            FTxtContent.Text = vItem.Content;
            FDtpDueDate.Value = vItem.DueDate;
            FCmbPriority.SelectedValue = vItem.Priority;
            FChkDone.Checked = vItem.IsCompleted;
        }

        /// <summary>
        /// 選択中のアイテムIDを取得
        /// </summary>
        /// <returns>選択中のアイテムのID</returns>
        private int GetSelectedItemId() => (FLstItems.SelectedItem as TodoItem)?.Id ?? C_UnselectedId;
        #endregion

        #region ToDo操作
        /// <summary>
        /// 追加アイテムを処理
        /// </summary>
        private void AddItem() {
            using (var wForm = new TodoEditForm(new TodoItem())) {
                if (wForm.ShowDialog() == DialogResult.OK) {
                    try {
                        var wAddedItem = wForm.Item;
                        FService.AddOrUpdate(wAddedItem);
                        UpdateView(wAddedItem.Id);
                    } catch (ArgumentException wEx) {
                        MessageBox.Show(this, wEx.Message, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    } catch (Exception wEx) {
                        MessageBox.Show(this, $"保存に失敗しました。\n{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// アイテムを編集
        /// </summary>
        private void EditItem() {
            if (!(FLstItems.SelectedItem is TodoItem wSelected)) return;

            using (var wForm = new TodoEditForm(wSelected)) {
                if (wForm.ShowDialog() == DialogResult.OK) {
                    try {
                        var wEditedItem = wForm.Item;
                        FService.AddOrUpdate(wEditedItem);
                        UpdateView(wEditedItem.Id);
                    } catch (ArgumentException wEx) {
                        MessageBox.Show(this, wEx.Message, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    } catch (InvalidOperationException wEx) {
                        MessageBox.Show(this, wEx.Message, "編集エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    } catch (Exception wEx) {
                        MessageBox.Show(this, $"編集に失敗しました。\n{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// アイテムを削除
        /// </summary>
        private void DeleteItem() {
            if (!(FLstItems.SelectedItem is TodoItem wSelected)) return;

            var wConfirm = MessageBox.Show(this, $"「{wSelected.Title}」を削除しますか？", "削除確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (wConfirm != DialogResult.Yes) return;

            try {
                FService.Delete(wSelected.Id);
                UpdateView(C_UnselectedId);
            } catch (InvalidOperationException wEx) {
                MessageBox.Show(this, wEx.Message, "削除エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception wEx) {
                MessageBox.Show(this, $"削除に失敗しました。\n{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// アイテムを読み込む
        /// </summary>
        private void LoadItems() {
            using (var wDialog = new OpenFileDialog()) {
                wDialog.Title = "ToDoファイルの読み込み";
                wDialog.Filter = C_FileDialogFilter;
                wDialog.InitialDirectory = string.IsNullOrEmpty(FCurrentFilePath)
                    ? Application.StartupPath
                    : Path.GetDirectoryName(Path.GetFullPath(FCurrentFilePath));

                if (wDialog.ShowDialog(this) != DialogResult.OK) return;

                try {
                    FService.Import(wDialog.FileName);
                    FCurrentFilePath = wDialog.FileName;
                    UpdateView(C_UnselectedId);
                    MessageBox.Show(this, "データを読み込みました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                } catch (ArgumentException wEx) {
                    MessageBox.Show(this, wEx.Message, "読込エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (IOException wEx) {
                    MessageBox.Show(this, $"ファイルにアクセスできませんでした。\n{wEx.Message}", "読込エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (UnauthorizedAccessException wEx) {
                    MessageBox.Show(this, $"ファイルのアクセス権限がありません。\n{wEx.Message}", "読込エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (NotSupportedException wEx) {
                    MessageBox.Show(this, wEx.Message, "ファイル形式エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (InvalidOperationException wEx) { // JsonException 等のファイル形式別の例外もここで捕捉
                    MessageBox.Show(this, $"ファイルの内容が不正です。\n{wEx.Message}", "ファイル内容エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (Exception wEx) {
                    MessageBox.Show(this, $"読み込みに失敗しました。\n{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// アイテムを保存する
        /// </summary>
        private void SaveItems() {
            using (var wDialog = new SaveFileDialog()) {
                wDialog.Title = "ToDoファイルの保存";
                wDialog.Filter = C_FileDialogFilter;
                wDialog.FileName = Path.GetFileName(FCurrentFilePath);
                wDialog.InitialDirectory = string.IsNullOrEmpty(FCurrentFilePath)
                    ? Application.StartupPath
                    : Path.GetDirectoryName(Path.GetFullPath(FCurrentFilePath));

                if (wDialog.ShowDialog(this) != DialogResult.OK) return;

                try {
                    FService.Export(wDialog.FileName);
                    FCurrentFilePath = wDialog.FileName;
                    MessageBox.Show(this, "データを保存しました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                } catch (ArgumentException wEx) {
                    MessageBox.Show(this, wEx.Message, "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (IOException wEx) {
                    MessageBox.Show(this, $"ファイルにアクセスできませんでした。\n{wEx.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (UnauthorizedAccessException wEx) {
                    MessageBox.Show(this, $"ファイルのアクセス権限がありません。\n{wEx.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (NotSupportedException wEx) {
                    MessageBox.Show(this, wEx.Message, "ファイル形式エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (Exception wEx) {
                    MessageBox.Show(this, $"保存に失敗しました。\n{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// アイテムを期限順ソート
        /// </summary>
        private void SortItemsByDueDate() {
            FService.SortByDueDate();
            UpdateView(GetSelectedItemId());
        }

        /// <summary>
        /// アイテムを追加順ソート
        /// </summary>
        private void SortItemsByAddedOrder() {
            FService.SortByAddedOrder();
            UpdateView(GetSelectedItemId());
        }
        #endregion

        #region イベントハンドラ
        private void FBtnAdd_Click(object sender, EventArgs e) => AddItem();
        private void FBtnEdit_Click(object sender, EventArgs e) => EditItem();
        private void FBtnDelete_Click(object sender, EventArgs e) => DeleteItem();
        private void FBtnLoad_Click(object sender, EventArgs e) => LoadItems();
        private void FBtnSave_Click(object sender, EventArgs e) => SaveItems();
        private void SortByDueDateToolStripMenuItem_Click(object sender, EventArgs e) => SortItemsByDueDate();
        private void SortByAddedOrderToolStripMenuItem_Click(object sender, EventArgs e) => SortItemsByAddedOrder();
        private void FLstItems_SelectedIndexChanged(object sender, EventArgs e) => UpdateFields(FLstItems.SelectedItem as TodoItem);
        private void FTxtSearch_TextChanged(object sender, EventArgs e) => UpdateView(GetSelectedItemId());
        #endregion
    }
}