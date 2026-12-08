using System;
using System.Linq;
using NUnit.Framework;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManagerTests {
    /// <summary>
    /// TodoServiceの単体テストクラス
    /// </summary>
    [TestFixture]
    public class TodoServiceTests {
        #region GetItems
        /// <summary>
        /// GetItemsで、検索ワードにマッチするアイテムがあるとき、マッチしたアイテムだけが返されること
        /// </summary>
        /// <param name="vFilterWord">タイトルまたは内容の検索ワード</param>
        /// <param name="vExpectedIds">検索が期待されるアイテムのID</param>
        [TestCase("Title", new[] { 1 }, Description = "タイトルだけ部分一致")]
        [TestCase("Content", new[] { 2 }, Description = "内容だけ部分一致")]
        [TestCase("Both", new[] { 1, 2 }, Description = "タイトルと内容で部分一致")]
        public void GetItems_TitleまたはContentに部分一致する文字列で検索したとき_部分一致するアイテムだけが全て返される(string vFilterWord, int[] vExpectedIds) {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Title1", Content = "Both1" };
            var wItem2 = new TodoItem { Title = "Both2", Content = "Content2" };
            var wItem3 = new TodoItem { Title = "Dummy3", Content = "Dummy3" };
            wService.AddOrUpdate(wItem1); // Id = 1
            wService.AddOrUpdate(wItem2); // Id = 2
            wService.AddOrUpdate(wItem3); // Id = 3

            var wActualIds = wService.GetItems(vFilterWord).Select(x => x.Id).ToArray();
            Assert.That(wActualIds, Is.EqualTo(vExpectedIds));
        }

        /// <summary>
        /// GetItemsで、大文字小文字を区別せず検索ワードにマッチするアイテムがあるとき、マッチしたアイテムだけが返されること
        /// </summary>
        /// <param name="vFilterWord">タイトルまたは内容の検索ワード</param>
        /// <param name="vExpectedIds">検索が期待されるアイテムのID</param>
        [TestCase("lower", new[] { 1, 2 }, Description = "検索ワードが小文字")]
        [TestCase("UPPER", new[] { 1, 2 }, Description = "検索ワードが大文字")]
        public void GetItems_TitleまたはContentに大文字小文字を区別せず部分一致する文字列で検索したとき_部分一致するアイテムだけが全て返される(string vFilterWord, int[] vExpectedIds) {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "lower1", Content = "upper1" };
            var wItem2 = new TodoItem { Title = "UPPER2", Content = "LOWER2" };
            var wItem3 = new TodoItem { Title = "Dummy3", Content = "Dummy3" };
            wService.AddOrUpdate(wItem1); // Id = 1
            wService.AddOrUpdate(wItem2); // Id = 2
            wService.AddOrUpdate(wItem3); // Id = 3

            var wActualIds = wService.GetItems(vFilterWord).Select(x => x.Id).ToArray();
            Assert.That(wActualIds, Is.EqualTo(vExpectedIds));
        }

        /// <summary>
        /// GetItemsで、検索ワードにマッチするアイテムがないとき、一件も返されないこと
        /// </summary>
        [Test]
        public void GetItems_TitleにもContentにも部分一致しない文字列で検索したとき_一件も返されない() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Title1", Content = "Content1" };
            wService.AddOrUpdate(wItem1);

            Assert.That(wService.GetItems("No Match").ToList(), Is.Empty);
        }

        /// <summary>
        /// GetItemsで、検索ワードが未入力（null. 空, スペースのみ）のとき、全件返されること
        /// </summary>
        /// <param name="vFilterWord">タイトルまたは内容の検索ワード</param>
        [TestCase(null, Description = "検索ワードがnull")]
        [TestCase("", Description = "検索ワードが未入力")]
        [TestCase(" ", Description = "検索ワードがスペースのみ（半角）")]
        [TestCase("　", Description = "検索ワードがスペースのみ（全角）")]
        public void GetItems_検索ワードが空欄のとき_全件返される(string vFilterWord) {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "have half-width space", Content = "" };
            var wItem2 = new TodoItem { Title = "have　full-width　space", Content = null };
            wService.AddOrUpdate(wItem1); // Id = 1
            wService.AddOrUpdate(wItem2); // Id = 2

            var wActualIds = wService.GetItems(vFilterWord).Select(x => x.Id).ToArray();
            Assert.That(wActualIds, Is.EqualTo(new[] { 1, 2 }));
        }
        #endregion

        /// <summary>
        /// AddOrUpdateで、未登録のアイテムを指定したとき、正しく新規追加されること
        /// </summary>
        [Test]
        public void AddOrUpdate_Idが0のアイテムを指定したとき_リストに追加される() {
            var wService = new TodoService();
            var wItem = new TodoItem {
                // Id = 0,
                Title = "Title",
                Content = "Content",
                DueDate = new DateTime(2026, 12, 8),
                Priority = PriorityEnum.High,
                IsCompleted = true
            };
            wService.AddOrUpdate(wItem); // Id = 1 に更新

            var wActualItems = wService.GetItems(null).ToList();
            Assert.That(wActualItems.Count, Is.EqualTo(1));
            Assert.That(wActualItems[0].Id, Is.EqualTo(1));
            Assert.That(wActualItems[0].Title, Is.EqualTo("Title"));
            Assert.That(wActualItems[0].Content, Is.EqualTo("Content"));
            Assert.That(wActualItems[0].DueDate, Is.EqualTo(new DateTime(2026, 12, 8)));
            Assert.That(wActualItems[0].Priority, Is.EqualTo(PriorityEnum.High));
            Assert.That(wActualItems[0].IsCompleted, Is.True);
        }

        /// <summary>
        /// AddOrUpdateで、既存アイテムを指定したとき、正しく更新されること
        /// </summary>
        [Test]
        public void AddOrUpdate_Idが0でない既存アイテムを指定したとき_既存アイテムが更新される() {
            var wService = new TodoService();
            var wItem = new TodoItem {
                Title = "Title",
                Content = "Content",
                DueDate = new DateTime(2026, 12, 8),
                Priority = PriorityEnum.High,
                IsCompleted = true
            };
            wService.AddOrUpdate(wItem);

            // Id = 1
            wItem.Title = "Updated Title";
            wItem.Content = "Updated Content";
            wItem.DueDate = new DateTime(2026, 12, 9);
            wItem.Priority = PriorityEnum.Low;
            wItem.IsCompleted = false;
            wService.AddOrUpdate(wItem); // Id = 1 のまま更新

            var wActualItems = wService.GetItems(null).ToList();
            Assert.That(wActualItems.Count, Is.EqualTo(1));
            Assert.That(wActualItems[0].Id, Is.EqualTo(1));
            Assert.That(wActualItems[0].Title, Is.EqualTo("Updated Title"));
            Assert.That(wActualItems[0].Content, Is.EqualTo("Updated Content"));
            Assert.That(wActualItems[0].DueDate, Is.EqualTo(new DateTime(2026, 12, 9)));
            Assert.That(wActualItems[0].Priority, Is.EqualTo(PriorityEnum.Low));
            Assert.That(wActualItems[0].IsCompleted, Is.False);
        }

        /// <summary>
        /// AddOrUpdateで、引き数がnullのとき、例外が発生すること
        /// </summary>
        [Test]
        public void AddOrUpdate_引き数がnullのとき_例外が発生する() {
            var wService = new TodoService();
            Assert.That(() => wService.AddOrUpdate(null), Throws.ArgumentNullException);
        }

        /// <summary>
        /// AddOrUpdateで、既存アイテムに存在しないアイテムを更新したとき、例外が発生すること
        /// </summary>
        /// <param name="vId">アイテムのID</param>
        [TestCase(99, Description = "不正なID（正値）")]
        [TestCase(-1, Description = "不正なID（負値）")]

        public void AddOrUpdate_存在しないIdをもつアイテムを与えたとき_例外が発生する(int vId) {
            var wService = new TodoService();
            var wNotExistItem = new TodoItem { Id = vId, Title = "Not Exist" };

            Assert.That(() => wService.AddOrUpdate(wNotExistItem), Throws.TypeOf<InvalidOperationException>());
        }

        #region Delete

        /// <summary>
        /// Deleteで、存在するIdを指定したとき、正しく削除されること
        /// </summary>
        [Test]
        public void Delete_存在するIdを指定したとき_指定したアイテムのみが削除される() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Title1" };
            var wItem2 = new TodoItem { Title = "Title2" };
            wService.AddOrUpdate(wItem1); // Id = 1
            wService.AddOrUpdate(wItem2); // Id = 2
            wService.Delete(1);

            var wActualIds = wService.GetItems(null).Select(x => x.Id).ToArray();
            Assert.That(wActualIds, Is.EqualTo(new[] { 2 }));
        }

        /// <summary>
        /// Deleteで、存在しないIdを指定したとき、例外が発生すること
        /// </summary>
        [Test]
        public void Delete_存在しないIdを指定したとき_例外が発生すること() {
            var wService = new TodoService();
            var wItem = new TodoItem { Title = "Title" };
            wService.AddOrUpdate(wItem); // Id = 1

            Assert.That(() => wService.Delete(99), Throws.TypeOf<InvalidOperationException>());
        }
        #endregion

        #region Validate 正常系
        /// <summary>
        /// Validateで、タイトルの文字数が正しいとき、例外が発生しないこと
        /// </summary>
        /// <param name="vLength">タイトルの文字数</param>
        [TestCase(1, Description = "タイトルが1文字（最小）")]
        [TestCase(20, Description = "タイトルが20文字（最大）")]
        public void Validate_Titleが1文字以上20文字以下のとき_例外が発生しない(int vLength) {
            var wItem = new TodoItem { Title = new string('a', vLength) };
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで、タイトルの前後に空白を含むとき、例外が発生しないこと
        /// </summary>
        /// <param name="vTitle">タイトル</param>
        [TestCase(" Test ", Description = "タイトルの前後にスペース（半角）")]
        [TestCase("　Test　", Description = "タイトルの前後にスペース（全角）")]
        public void Validate_Titleの先頭と末尾にスペースを含むとき_例外が発生しない(string vTitle) {
            var wItem = new TodoItem { Title = vTitle };
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで、内容が未設定のとき、例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_Contentがnullのとき_例外が発生しない() {
            var wItem = new TodoItem { Title = "Test", Content = null };
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで、内容の文字数が正しいとき、例外が発生しないこと
        /// </summary>
        /// <param name="vLength">内容の文字数</param>
        [TestCase(0, Description = "内容が0文字（最小・未入力）")]
        [TestCase(150, Description = "内容が150文字（最大）")]
        public void Validate_Contentが0文字以上150文字以下のとき_例外が発生しない(int vLength) {
            var wItem = new TodoItem { Title = "Test", Content = new string('a', vLength) };
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }
        #endregion

        #region Validate 異常系
        /// <summary>
        /// Validateで、引き数がnullのとき、例外が発生すること
        /// </summary>
        [Test]
        public void Validate_引数がnullのとき_例外が発生する() {
            Assert.That(() => TodoService.Validate(null), Throws.ArgumentNullException);
        }

        /// <summary>
        /// Validateで、タイトルが未設定のとき、例外が発生すること
        /// </summary>
        [Test]
        public void Validate_Titleがnullのとき_例外が発生する() {
            var wItem = new TodoItem { Title = null };
            Assert.That(() => TodoService.Validate(wItem), Throws.ArgumentException);
        }

        /// <summary>
        /// Validateで、タイトルが空欄のとき、例外が発生すること
        /// </summary>
        /// <param name="vTitle">タイトル</param>
        [TestCase("", Description = "タイトルが未入力")]
        [TestCase(" ", Description = "タイトルがスペースのみ（半角）")]
        [TestCase("　", Description = "タイトルがスペースのみ（全角）")]
        public void Validate_Titleが空欄のとき_例外が発生する(string vTitle) {
            var wItem = new TodoItem { Title = vTitle };
            Assert.That(() => TodoService.Validate(wItem), Throws.ArgumentException);
        }

        /// <summary>
        /// Validateで、タイトルの文字数が上限を超えたとき、例外が発生すること
        /// </summary>
        [Test]
        public void Validate_Titleが21文字以上のとき_例外が発生する() {
            var wItem = new TodoItem { Title = new string('a', 21) };
            Assert.That(() => TodoService.Validate(wItem), Throws.ArgumentException);
        }

        /// <summary>
        /// Validateで、内容の文字数が上限を超えたとき、例外が発生すること
        /// </summary>
        [Test]
        public void Validate_Contentが151文字以上のとき_例外が発生する() {
            var wItem = new TodoItem { Title = "Test", Content = new string('a', 151) };
            Assert.That(() => TodoService.Validate(wItem), Throws.ArgumentException);
        }
        #endregion

        /// <summary>
        /// SortByDueDateで、複数の異なる期限のアイテムをソートしたとき、正しくソートされること
        /// </summary>
        [Test]
        public void SortByDueDate_DueDateが異なる複数のアイテムをソートしたとき_リストがDueDateの昇順に書き変わること() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Today + 1", DueDate = DateTime.Today.AddDays(1) }; // Id = 1
            var wItem2 = new TodoItem { Title = "Today + 2", DueDate = DateTime.Today.AddDays(2) }; // Id = 2
            var wItem3 = new TodoItem { Title = "Today", DueDate = DateTime.Today }; // Id = 3
            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);
            wService.AddOrUpdate(wItem3);

            wService.SortByDueDate();
            var wActualIds = wService.GetItems(null).Select(x => x.Id).ToArray();

            Assert.That(wActualIds, Is.EqualTo(new[] { 3, 1, 2 }));
        }

        /// <summary>
        /// SortByAddedOrderで、複数のアイテムをソートしたとき、正しくソートされること
        /// </summary>
        [Test]
        public void SortByAddedOrder_Idが異なる複数のアイテムをソートしたとき_リストがIdの昇順に書き変わること() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Id = 1", DueDate = DateTime.Today.AddDays(1) }; // Id = 1
            var wItem2 = new TodoItem { Title = "Id = 2", DueDate = DateTime.Today.AddDays(2) }; // Id = 2
            var wItem3 = new TodoItem { Title = "Id = 3", DueDate = DateTime.Today }; // Id = 3
            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);
            wService.AddOrUpdate(wItem3);

            wService.SortByDueDate(); // Id 順番のシャッフル
            wService.SortByAddedOrder();
            var wActualIds = wService.GetItems(null).Select(x => x.Id).ToArray();

            Assert.That(wActualIds, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        /// <summary>
        /// SortByDueDateで、アイテムが0件のとき、例外が発生しないこと
        /// </summary>
        [Test]
        public void SortByDueDateで_アイテムが0件でソートしたとき_リストが0件のままで例外が発生しない() {
            var wService = new TodoService();
            Assert.That(() => wService.SortByDueDate(), Throws.Nothing);
            Assert.That(wService.GetItems(null).ToList(), Is.Empty);
        }

        /// <summary>
        /// SortByAddedOrderで、アイテムが0件のとき、例外が発生しないこと
        /// </summary>
        [Test]
        public void SortByAddedOrderで_アイテムが0件でソートしたとき_リストが0件のままで例外が発生しない() {
            var wService = new TodoService();
            Assert.That(() => wService.SortByAddedOrder(), Throws.Nothing);
            Assert.That(wService.GetItems(null).ToList(), Is.Empty);
        }
    }
}