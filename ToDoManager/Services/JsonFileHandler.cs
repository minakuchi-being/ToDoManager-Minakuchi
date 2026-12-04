using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// JSONファイルの操作を行うヘルパークラス
    /// </summary>
    public class JsonFileHandler : IFileHandler {
        /// <summary>
        /// JSONファイルからToDoアイテムを読み込む
        /// </summary>
        /// <param name="vJsonPath">読み込むJSONファイルパス</param>
        /// <returns>ToDoアイテムのリスト。読込結果が null の場合は空のリスト</returns>
        public List<TodoItem> Import(string vJsonPath) {
            try {
                string wJson = File.ReadAllText(vJsonPath, Encoding.UTF8);
                return JsonConvert.DeserializeObject<List<TodoItem>>(wJson) ?? new List<TodoItem>();
            } catch (JsonException wEx) {
                throw new InvalidOperationException(wEx.Message, wEx); // JSON 専用の catch を MainForm 側に加えなくてよくするため。
            }
        }

        /// <summary>
        /// ToDoアイテムをJSONファイルに保存する
        /// </summary>
        /// <param name="vJsonPath">保存先のJSONファイルパス</param>
        /// <param name="vItems">ToDoアイテムのコレクション</param>
        public void Export(string vJsonPath, IEnumerable<TodoItem> vItems) {
            string wJson = JsonConvert.SerializeObject(vItems.ToList(), Formatting.Indented);
            File.WriteAllText(vJsonPath, wJson, Encoding.UTF8);
        }
    }
}
