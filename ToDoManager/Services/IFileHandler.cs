using System.Collections.Generic;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// ファイル操作を行うインターフェース
    /// </summary>
    public interface IFileHandler {
        /// <summary>
        /// ToDoアイテムを読み込む
        /// </summary>
        /// <param name="vFilePath">読み込むファイルパス</param>
        /// <returns>ToDoアイテムのリスト</returns>
        List<TodoItem> Import(string vFilePath);

        /// <summary>
        /// ToDoアイテムを保存する
        /// </summary>
        /// <param name="vFilePath">保存先のファイルパス</param>
        /// <param name="vItems">ToDoアイテムのコレクション</param>
        void Export(string vFilePath, IEnumerable<TodoItem> vItems);
    }
}