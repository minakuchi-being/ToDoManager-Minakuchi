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
        /// <param name="vXmlPath">読み込むXMLファイルパス</param>
        /// <returns>ToDoアイテムのリスト</returns>
        public List<TodoItem> Import(string vXmlPath) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var wReader = new StreamReader(vXmlPath)) return (List<TodoItem>)wSerializer.Deserialize(wReader);
        }

        /// <summary>
        /// ToDoアイテムをXMLファイルに保存する
        /// </summary>
        /// <param name="vXmlPath">保存先のXMLファイルパス</param>
        /// <param name="vItems">ToDoアイテムのコレクション</param>
        public void Export(string vXmlPath, IEnumerable<TodoItem> vItems) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var wWriter = new StreamWriter(vXmlPath)) wSerializer.Serialize(wWriter, vItems.ToList());
        }
    }
}
