using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// XMLファイルの操作を行うヘルパークラス
    /// </summary>
    public class XmlFileHandler : IFileHandler {
        /// <summary>
        /// ToDoアイテムをXMLファイルから読み込む
        /// </summary>
        /// <param name="vFilePath">読み込むXMLファイルパス</param>
        /// <returns>ToDoアイテムのリスト。読込結果が null の場合は空のリスト</returns>
        public List<TodoItem> Import(string vFilePath) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var wReader = new StreamReader(vFilePath))
                return (List<TodoItem>)wSerializer.Deserialize(wReader) ?? new List<TodoItem>();
        }

        /// <summary>
        /// ToDoアイテムをXMLファイルに保存する
        /// </summary>
        /// <param name="vFilePath">保存先のXMLファイルパス</param>
        /// <param name="vItems">ToDoアイテムのコレクション</param>
        public void Export(string vFilePath, IEnumerable<TodoItem> vItems) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var wWriter = new StreamWriter(vFilePath)) wSerializer.Serialize(wWriter, vItems.ToList());
        }
    }
}