using System;
using System.IO;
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
        private string FCurrentFilePath;
        private const string C_FileDialogFilter = "すべてのファイル (*.xml;*.json)|*.xml;*.json|XMLファイル (*.xml)|*.xml|JSONファイル (*.json)|*.json";

        public MainForm() {
            InitializeComponent();
            SetFieldsReadOnly();
            UpdateList();
        }
        #endregion

        #region UI操作
        /// <summary>
        /// ToDoリストを更新
        /// </summary>
        private void UpdateList() {
            FLstItems.Items.Clear();
            foreach (var wItem in FService.GetItems()) FLstItems.Items.Add(wItem);

            UpdateFields();
        }

        /// <summary>
        /// フィールドを読み取り専用にする
        /// </summary>
        private void SetFieldsReadOnly() {
            FTxtTitle.ReadOnly = true;
            FTxtContent.ReadOnly = true;
            FDtpDueDate.Enabled = false;
            FChkDone.Enabled = false;
        }
        #endregion

        #region ToDo操作
        /// <summary>
        /// 追加アイテムを処理
        /// </summary>
        private void AddItem() {
            using (var wForm = new TodoEditForm(new TodoItem())) {
                if (wForm.ShowDialog() == DialogResult.OK) {
                    try {
                        FService.AddOrUpdate(wForm.Item);
                        UpdateList();
                    } catch (ArgumentException wEx) {
                        MessageBox.Show(this, wEx.Message, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    } catch (Exception wEx) {
                        MessageBox.Show(this, $"保存に失敗しました：{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        FService.AddOrUpdate(wForm.Item);
                        UpdateList();
                    } catch (ArgumentException wEx) {
                        MessageBox.Show(this, wEx.Message, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    } catch (InvalidOperationException wEx) {
                        MessageBox.Show(this, wEx.Message, "編集エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    } catch (Exception wEx) {
                        MessageBox.Show(this, $"編集に失敗しました：{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                UpdateList();
            } catch (InvalidOperationException wEx) {
                MessageBox.Show(this, wEx.Message, "削除エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception wEx) {
                MessageBox.Show(this, $"削除に失敗しました：{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                if (!string.IsNullOrEmpty(FCurrentFilePath)) {
                    wDialog.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(FCurrentFilePath));
                }

                if (wDialog.ShowDialog(this) != DialogResult.OK) return;

                try {
                    FService.Import(wDialog.FileName);
                    FCurrentFilePath = wDialog.FileName;
                    //UpdateView(C_UnselectedId);
                    MessageBox.Show(this, "データを読み込みました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                } catch (ArgumentException wEx) {
                    MessageBox.Show(this, wEx.Message, "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (NotSupportedException wEx) {
                    MessageBox.Show(this, wEx.Message, "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (IOException wEx) {
                    MessageBox.Show(this, $"ファイルにアクセスできませんでした: {wEx.Message}", "読込エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (UnauthorizedAccessException wEx) {
                    MessageBox.Show(this, $"ファイルのアクセス権限がありません: {wEx.Message}", "読込エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (InvalidOperationException wEx) { // JsonException 等のファイル形式別の例外もここで捕捉
                    MessageBox.Show(this, $"ファイル形式が不正なため読み込めませんでした: {wEx.Message}", "ファイル形式エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (Exception wEx) {
                    MessageBox.Show(this, $"読み込みに失敗しました：{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                if (wDialog.ShowDialog(this) != DialogResult.OK) return;

                try {
                    FService.Export(wDialog.FileName);
                    FCurrentFilePath = wDialog.FileName;
                    MessageBox.Show(this, "データを保存しました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                } catch (ArgumentException wEx) {
                    MessageBox.Show(this, wEx.Message, "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (NotSupportedException wEx) {
                    MessageBox.Show(this, wEx.Message, "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (IOException wEx) {
                    MessageBox.Show(this, $"ファイルにアクセスできませんでした: {wEx.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (UnauthorizedAccessException wEx) {
                    MessageBox.Show(this, $"ファイルのアクセス権限がありません: {wEx.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } catch (Exception wEx) {
                    MessageBox.Show(this, $"保存に失敗しました：{wEx.Message}", "システムエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// アイテムを期限順ソート
        /// </summary>
        private void SortItemsByDueDate() {
            FService.SortByDueDate();
            UpdateList();
        }

        /// <summary>
        /// アイテムを追加順ソート
        /// </summary>
        private void SortItemsByAddedOrder() {
            FService.SortByAddedOrder();
            UpdateList();
        }

        /// <summary>
        /// 右側フィールドの更新
        /// </summary>
        /// <param name="vItem">表示するTodoアイテム。デフォルト引き数（null）なら初期表示</param>
        private void UpdateFields(TodoItem vItem = null) {
            if (vItem == null) {
                FTxtTitle.Text = string.Empty;
                FTxtContent.Text = string.Empty;
                FDtpDueDate.Value = DateTime.Today;
                FChkDone.Checked = false;
                return;
            }
            FTxtTitle.Text = vItem.Title;
            FTxtContent.Text = vItem.Content;
            FDtpDueDate.Value = vItem.DueDate;
            FChkDone.Checked = vItem.IsCompleted;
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
        #endregion
    }
}