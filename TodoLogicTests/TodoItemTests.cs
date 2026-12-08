using System;
using NUnit.Framework;
using ToDoManager.Models;

namespace ToDoManagerTests {
    /// <summary>
    /// TodoItemの単体テストクラス
    /// </summary>
    [TestFixture]
    public class TodoItemTests {
        /// <summary>
        /// コンストラクタ_インスタンス化したとき_デフォルト値が仕様通りであること
        /// </summary>
        [Test]
        public void コンストラクタ_インスタンス化したとき_デフォルト値が設定されること() {
            var wItem = new TodoItem();

            // Id Title, Content はデフォルト値について仕様がないため、テスト対象外とする
            Assert.That(wItem.DueDate, Is.EqualTo(DateTime.Today));
            Assert.That(wItem.Priority, Is.EqualTo(PriorityEnum.Medium));
            Assert.That(wItem.IsCompleted, Is.False);
        }

        /// <summary>
        /// ToStringが期待通りのフォーマットを返すこと
        /// </summary>
        [Test]
        public void ToString_IsCompletedがtrueのとき_完了付きフォーマットになる() {
            var wItem = new TodoItem { Title = "Test", IsCompleted = true };
            Assert.AreEqual("[完了] Test", wItem.ToString());
        }

        /// <summary>
        /// ToStringが期待通りのフォーマットを返すこと
        /// </summary>
        [Test]
        public void ToString_IsCompletedがfalseのとき_未付きフォーマットになる() {
            var wItem = new TodoItem { Title = "Test", IsCompleted = false };
            Assert.AreEqual("[未] Test", wItem.ToString());
        }
    }
}
