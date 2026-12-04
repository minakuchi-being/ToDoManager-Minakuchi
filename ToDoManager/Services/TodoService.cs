using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// ToDoアイテムの管理や永続化を行うサービスクラス
    /// </summary>
    public class TodoService {
        #region フィールド
        private List<TodoItem> FItems = new List<TodoItem>();
        private int FNextId = 1;

        private const int C_TitleMaxLength = 20;
        private const int C_ContentMaxLength = 150;

        private static readonly IReadOnlyDictionary<string, IFileHandler> C_FileHandlerTable = new Dictionary<string, IFileHandler> {
            { ".xml", new XmlFileHandler() },
            { ".json", new JsonFileHandler() }
        };
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TodoService() { }

        #region publicメソッド
        /// <summary>
        /// 検索にマッチするTodoアイテム一覧を取得する
        /// </summary>
        /// <param name="vFilterWord">タイトルまたは内容の検索ワード。null, 空欄, スペースのみ なら全アイテムを返す</param>
        /// <returns>検索にマッチしたToDoアイテム一覧</returns>
        public IEnumerable<TodoItem> GetItems(string vFilterWord) {
            if (string.IsNullOrWhiteSpace(vFilterWord)) return FItems;

            return FItems.Where(x =>
                x.Title?.IndexOf(vFilterWord, StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.Content?.IndexOf(vFilterWord, StringComparison.OrdinalIgnoreCase) >= 0
                );
        }

        /// <summary>
        /// ToDoアイテムを追加または更新
        /// </summary>
        /// <param name="vItem">追加または更新するToDoアイテム</param>
        public void AddOrUpdate(TodoItem vItem) {
            if (vItem == null) throw new ArgumentNullException(nameof(vItem));

            if (vItem.Id == 0) {
                Add(vItem);
            } else {
                Update(vItem);
            }
        }

        /// <summary>
        /// 新しいToDoアイテムをコレクションに追加
        /// </summary>
        /// <param name="vItem">ToDoアイテム</param>
        private void Add(TodoItem vItem) {
            vItem.Id = FNextId++;
            FItems.Add(vItem);
        }

        /// <summary>
        /// 既存のToDoアイテムの内容を更新
        /// </summary>
        /// <param name="vItem">ToDoアイテム</param>
        private void Update(TodoItem vItem) {
            TodoItem wExisting = FItems.FirstOrDefault(x => x.Id == vItem.Id);
            if (wExisting == null) throw new InvalidOperationException("更新対象のToDoが存在しません。");

            wExisting.Title = vItem.Title;
            wExisting.Content = vItem.Content;
            wExisting.DueDate = vItem.DueDate;
            wExisting.Priority = vItem.Priority;
            wExisting.IsCompleted = vItem.IsCompleted;
        }

        /// <summary>
        /// 既存のToDoアイテムをコレクションから削除
        /// </summary>
        /// <param name="vId">ToDoアイテムのID</param>
        public void Delete(int vId) {
            int wTargetIndex = FItems.FindIndex(x => x.Id == vId);
            if (wTargetIndex < 0) throw new InvalidOperationException("削除対象のToDoが存在しません。");

            FItems.RemoveAt(wTargetIndex);
        }

        /// <summary>
        /// ToDoアイテムのバリデート
        /// </summary>
        /// <param name="vItem">チェックするアイテム</param>
        public static void Validate(TodoItem vItem) {
            if (vItem == null) throw new ArgumentNullException(nameof(vItem));

            string wTitle = vItem.Title;
            if (string.IsNullOrEmpty(wTitle)) throw new ArgumentException("タイトルを入力してください。");
            if (wTitle.All(char.IsWhiteSpace)) throw new ArgumentException("タイトルに空白のみは設定できません。");
            if (wTitle.Length > C_TitleMaxLength) throw new ArgumentException($"タイトルは{C_TitleMaxLength}文字以内で入力してください。");

            string wContent = vItem.Content;
            if (wContent?.Length > C_ContentMaxLength) throw new ArgumentException($"内容は{C_ContentMaxLength}文字以内で入力してください。");
        }
        /// <summary>
        /// ファイルから読込
        /// </summary>
        public void Import(string vFilePath) {
            if (string.IsNullOrWhiteSpace(vFilePath)) throw new ArgumentException("ファイルパスが指定されていません。", nameof(vFilePath));
            if (!File.Exists(vFilePath)) throw new FileNotFoundException("指定されたファイルが見つかりません。", vFilePath);

            IFileHandler wHandler = GetFileHandler(vFilePath);
            FItems = wHandler.Import(vFilePath) ?? new List<TodoItem>();

            FNextId = FItems.Any() ? FItems.Max(x => x.Id) + 1 : 1;
        }

        /// <summary>
        /// ファイルに保存
        /// </summary>
        public void Export(string vFilePath) {
            if (string.IsNullOrWhiteSpace(vFilePath)) throw new ArgumentException("ファイルパスが指定されていません。", nameof(vFilePath));

            IFileHandler wHandler = GetFileHandler(vFilePath);
            wHandler.Export(vFilePath, FItems);
        }

        /// <summary>
        /// 拡張子に対応するファイルハンドラーを取得
        /// </summary>
        /// <param name="vFilePath">ファイルパス</param>
        /// <returns>ファイルハンドラー</returns>
        private static IFileHandler GetFileHandler(string vFilePath) {
            string wExtension = Path.GetExtension(vFilePath).ToLower();
            if (!C_FileHandlerTable.TryGetValue(wExtension, out IFileHandler wHandler)) throw new NotSupportedException($"未対応のファイル形式です（{wExtension}）。");

            return wHandler;
        }

        /// <summary>
        /// 期限順にソート
        /// </summary>
        public void SortByDueDate() => FItems = FItems.OrderBy(x => x.DueDate).ToList();

        /// <summary>
        /// 追加順にソート
        /// </summary>
        public void SortByAddedOrder() => FItems = FItems.OrderBy(x => x.Id).ToList();
        #endregion
    }
}