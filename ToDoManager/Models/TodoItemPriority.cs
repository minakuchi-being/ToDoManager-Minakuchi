using System.Collections.Generic;
using System.Windows.Forms;

namespace ToDoManager.Models {
    /// <summary>
    /// ToDoの優先度
    /// </summary>
    public enum PriorityEnum {
        Low,
        Medium,
        High
    }

    /// <summary>
    /// 優先度に関するヘルパークラス
    /// </summary>
    public static class PriorityHelper {
        /// <summary>
        /// 優先度と表示用文字列の対応辞書
        /// </summary>
        private static readonly IReadOnlyDictionary<PriorityEnum, string> C_PriorityTable = new Dictionary<PriorityEnum, string> {
            {PriorityEnum.Low, "低" },
            {PriorityEnum.Medium, "中" },
            {PriorityEnum.High, "高" }
        };
        
        /// <summary>
        /// 優先度のコンボボックスの初期設定を行う
        /// </summary>
        /// <param name="vComboBox">コンボボックス</param>
        public static void SetupComboBox(ComboBox vComboBox) {
            vComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            vComboBox.DisplayMember = "Value";
            vComboBox.ValueMember = "Key";
            vComboBox.DataSource = new BindingSource(C_PriorityTable, null);
        }
    }
}