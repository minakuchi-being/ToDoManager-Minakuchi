using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManagerTests {
    /// <summary>
    /// TodoServiceの単体テストクラス
    /// </summary>
    [TestFixture]
    public class TodoServiceTests {
        private string FTestDir;

        /// <summary>
        /// Import, Exportのテストで使用する一時ディレクトリを作成する
        /// </summary>
        [SetUp]
        public void SetUp() {
            FTestDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestFiles");
            Directory.CreateDirectory(FTestDir);
        }

        /// <summary>
        /// Import, Exportのテストで使用した一時ディレクトリを削除する
        /// </summary>
        [TearDown]
        public void TearDown() {
            if (Directory.Exists(FTestDir)) Directory.Delete(FTestDir, true);
        }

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

        #region AddOrUpdate
        /// <summary>
        /// AddOrUpdateで、未登録のアイテムを指定したとき、正しく新規追加されること
        /// </summary>
        [Test]
        public void AddOrUpdate_Idが0のアイテムを指定したとき_リストに追加される() {
            var wService = new TodoService();
            var wItem = new TodoItem {
                Title = "Title",
                Content = "Content",
                DueDate = new DateTime(2026, 12, 8),
                Priority = PriorityEnum.High,
                IsCompleted = true
            };
            wService.AddOrUpdate(wItem); // Id = 1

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
            wService.AddOrUpdate(wItem); // Id = 1 で追加

            var wNewItem = new TodoItem {
                Id = 1,
                Title = "Updated Title",
                Content = "Updated Content",
                DueDate = new DateTime(2026, 12, 9),
                Priority = PriorityEnum.Low,
                IsCompleted = false,
            };
            wService.AddOrUpdate(wNewItem); // Id = 1 のアイテムのプロパティ更新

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
        /// AddOrUpdateで、引数がnullのとき、例外が発生すること
        /// </summary>
        [Test]
        public void AddOrUpdate_引数がnullのとき_例外が発生する() {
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
        #endregion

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
        public void Delete_存在しないIdを指定したとき_例外が発生する() {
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
        /// Validateで、引数がnullのとき、例外が発生すること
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

        #region Import / Export 例外発生
        /// <summary>
        /// Importで、ファイルパスが未設定（null. 空, スペースのみ）のとき、例外が発生すること
        /// </summary>
        /// <param name="vFilePath">ファイルパス</param>
        [TestCase(null, Description = "ファイルパスがnull")]
        [TestCase("", Description = "ファイルパスが空")]
        [TestCase(" ", Description = "ファイルパスがスペースのみ（半角）")]
        [TestCase("　", Description = "ファイルパスがスペースのみ（全角）")]
        public void Import_ファイルパスが未設定のとき_例外が発生する(string vFilePath) {
            var wService = new TodoService();
            Assert.That(() => wService.Import(vFilePath), Throws.ArgumentException);
        }

        /// <summary>
        /// Importで、存在しないファイルパスを指定したとき、例外が発生すること
        /// </summary>
        [Test]
        public void Import_存在しないファイルパスを指定したとき_例外が発生する() {
            var wService = new TodoService();
            string wFilePath = Path.Combine(FTestDir, "not_exist.xml");
            Assert.That(() => wService.Import(wFilePath), Throws.TypeOf<FileNotFoundException>());
        }

        /// <summary>
        /// Importで、未対応の拡張子を指定したとき、例外が発生すること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        [TestCase("test.txt", Description = "未対応の拡張子（.txt）")]
        [TestCase("test", Description = "拡張子なし")]
        public void Import_未対応の拡張子を指定したとき_例外が発生する(string vFileName) {
            string wFilePath = Path.Combine(FTestDir, vFileName);
            File.WriteAllText(wFilePath, "dummy", Encoding.UTF8);

            var wService = new TodoService();
            Assert.That(() => wService.Import(wFilePath), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Importで、空のXMLファイルを読み込んだとき、例外が発生すること
        /// </summary>
        [Test]
        public void Import_空のXMLファイルを読み込んだとき_例外が発生する() {
            string wFilePath = Path.Combine(FTestDir, "empty.xml");
            File.WriteAllText(wFilePath, string.Empty, new UTF8Encoding(false));

            var wService = new TodoService();
            Assert.That(() => wService.Import(wFilePath), Throws.TypeOf<InvalidOperationException>());
        }

        /// <summary>
        /// Importで、内容が不正なファイルを読み込んだとき、例外が発生すること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        /// <param name="vContent">ファイルの内容</param>
        [TestCase("broken.xml", "<ArrayOfTodoItem>壊れたタグ</broken>", Description = "内容が不正なファイル（xml）")]
        [TestCase("broken.json", "[{\"Title\": \"壊れた構文]", Description = "内容が不正なファイル（json）")]
        public void Import_タグや構文が壊れたファイルを読み込んだとき_例外が発生する(string vFileName, string vContent) {
            string wFilePath = Path.Combine(FTestDir, vFileName);
            File.WriteAllText(wFilePath, vContent, Encoding.UTF8);

            var wService = new TodoService();
            Assert.That(() => wService.Import(wFilePath), Throws.TypeOf<InvalidOperationException>());
        }

        /// <summary>
        /// Exportで、ファイルパスが未設定（null. 空, スペースのみ）のとき、例外が発生すること
        /// </summary>
        /// <param name="vFilePath">ファイルパス</param>
        [TestCase(null, Description = "ファイルパスがnull")]
        [TestCase("", Description = "ファイルパスが空")]
        [TestCase(" ", Description = "ファイルパスがスペースのみ（半角）")]
        [TestCase("　", Description = "ファイルパスがスペースのみ（全角）")]
        public void Export_ファイルパスが未設定のとき_例外が発生する(string vFilePath) {
            var wService = new TodoService();
            Assert.That(() => wService.Export(vFilePath), Throws.ArgumentException);
        }

        /// <summary>
        /// Exportで、未対応の拡張子を指定したとき、例外が発生すること
        /// </summary>
        /// <param name="vFilePath">ファイルパス</param>
        [TestCase("test.txt", Description = "未対応の拡張子（.txt）")]
        [TestCase("test", Description = "拡張子なし")]
        public void Export_未対応の拡張子を指定したとき_例外が発生する(string vFilePath) {
            var wService = new TodoService();
            Assert.That(() => wService.Export(vFilePath), Throws.TypeOf<NotSupportedException>());
        }
        #endregion

        #region Import / Export 保存・読込成功
        /// <summary>
        /// Import, Exportで、ファイルに保存して読み込んだとき、正しく復元されること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        [TestCase("test.xml", Description = "アイテムの保存・読込（xml, 小文字）")]
        [TestCase("test.json", Description = "アイテムの保存・読込（json, 小文字）")]
        [TestCase("test.XML", Description = "アイテムの保存・読込（XML, 大文字）")]
        [TestCase("test.JSON", Description = "アイテムの保存・読込（JSON, 大文字）")]
        public void ImportAndExport_アイテムをファイルに保存して読み込んだとき_全てのプロパティが復元される(string vFileName) {
            var wExportService = new TodoService();
            var wItem1 = new TodoItem {
                Title = "Title",
                Content = "Content",
                DueDate = new DateTime(2026, 12, 7),
                Priority = PriorityEnum.High,
                IsCompleted = true
            };
            wExportService.AddOrUpdate(wItem1); // Id = 1

            string wFilePath = Path.Combine(FTestDir, vFileName);
            wExportService.Export(wFilePath);

            var wImportService = new TodoService();
            wImportService.Import(wFilePath);
            var wActualItem = wImportService.GetItems(null).ToList();

            Assert.That(wActualItem.Count, Is.EqualTo(1));
            Assert.That(wActualItem[0].Id, Is.EqualTo(1));
            Assert.That(wActualItem[0].Title, Is.EqualTo("Title"));
            Assert.That(wActualItem[0].Content, Is.EqualTo("Content"));
            Assert.That(wActualItem[0].DueDate, Is.EqualTo(new DateTime(2026, 12, 7)));
            Assert.That(wActualItem[0].Priority, Is.EqualTo(PriorityEnum.High));
            Assert.That(wActualItem[0].IsCompleted, Is.True);
        }

        /// <summary>
        /// Import, Exportで、ファイルを読込したあと保存したとき、ファイルロックのバグがでないこと
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        [TestCase("test.xml", Description = "アイテムの保存・読込（xml）")]
        [TestCase("test.json", Description = "アイテムの保存・読込（json）")]
        public void ImportAndExport_ファイルを読込したあと保存したとき_例外が発生しない(string vFileName) {
            var wService = new TodoService();
            string wFilePath = Path.Combine(FTestDir, vFileName);
            wService.Export(wFilePath);

            wService.Import(wFilePath);
            Assert.That(() => wService.Export(wFilePath), Throws.Nothing);
        }

        /// <summary>
        /// Importで、空のJSONファイルを読み込んだとき、0件のリストが返されること
        /// </summary>
        [Test]
        public void Import_空のJSONファイルを読み込んだとき_0件のリストが返される() {
            string wFilePath = Path.Combine(FTestDir, "empty.json");
            File.WriteAllText(wFilePath, string.Empty, new UTF8Encoding(false));

            var wService = new TodoService();
            wService.Import(wFilePath);
            Assert.That(wService.GetItems(null).ToList(), Is.Empty);
        }

        /// <summary>
        /// Importで、nullを表すファイルを読み込んだとき、0件のリストが返されること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        /// <param name="vContent">ファイル内容</param>
        [TestCase("null.xml", "<ArrayOfTodoItem xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:nil=\"true\" />\r\n", Description = "内容がnullのファイル（xml）")]
        [TestCase("null.json", "null", Description = "内容がnullのファイル（json）")]
        public void Import_リストがnullを表すファイルを読み込んだとき_0件のリストが返される(string vFileName, string vContent) {
            string wFilePath = Path.Combine(FTestDir, vFileName);
            File.WriteAllText(wFilePath, vContent, new UTF8Encoding(false));

            var wService = new TodoService();
            wService.Import(wFilePath);
            Assert.That(wService.GetItems(null).ToList(), Is.Empty);
        }

        /// <summary>
        /// Importで、アイテムが0件のファイルを読み込んだとき、次のIDが正しく採番されること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        [TestCase("test.xml", Description = "アイテム0件のファイル（xml）")]
        [TestCase("test.json", Description = "アイテム0件のファイル（json）")]
        public void Import_アイテムが0件のファイルを読み込んだとき_FNextIdが1にセットされる(string vFileName) {
            var wExportService = new TodoService();
            string wFilePath = Path.Combine(FTestDir, vFileName);
            wExportService.Export(wFilePath);
            
            var wImportService = new TodoService();
            wImportService.Import(wFilePath);

            var wNewItem = new TodoItem { Title = "Title" };
            wImportService.AddOrUpdate(wNewItem); // Id = FNextId で追加される

            Assert.That(wNewItem.Id, Is.EqualTo(1));
        }

        /// <summary>
        /// Importで、アイテムが1件以上のファイルを読み込んだとき、次のIDが正しく採番されること
        /// </summary>
        /// <param name="vFileName">ファイル名</param>
        [TestCase("have_items.xml", Description = "アイテム1件以上のファイル（xml）")]
        [TestCase("have_items.json", Description = "アイテム1件以上のファイル（json）")]
        public void Import_アイテムが1件以上のファイルを読み込んだとき_FNextIdが最大IDプラス1にセットされる(string vFileName) {
            var wExportService = new TodoService();
            var wItem1 = new TodoItem { Title = "Title1" };
            var wItem2 = new TodoItem { Title = "Title2" };
            wExportService.AddOrUpdate(wItem1); // Id = 1
            wExportService.AddOrUpdate(wItem2); // Id = 2 (最大ID)
            wExportService.Delete(1); // 空きIDを使用しない確認のため

            string wFilePath = Path.Combine(FTestDir, vFileName);
            wExportService.Export(wFilePath);

            var wImportService = new TodoService();
            wImportService.Import(wFilePath);

            var wNewItem = new TodoItem { Title = "Title" };
            wImportService.AddOrUpdate(wNewItem); // Id = FNextId で追加される

            Assert.That(wNewItem.Id, Is.EqualTo(3));
        }
        #endregion

        #region SortByDueDate / SortByAddedOrder
        /// <summary>
        /// SortByDueDateで、複数の異なる期限のアイテムをソートしたとき、期限順ソートされること
        /// </summary>
        [Test]
        public void SortByDueDate_DueDateが異なる複数のアイテムをソートしたとき_リストがDueDateの昇順に書き変わる() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Id = 1", DueDate = DateTime.Today.AddDays(1) };
            var wItem2 = new TodoItem { Title = "Id = 2", DueDate = DateTime.Today.AddDays(2) };
            var wItem3 = new TodoItem { Title = "Id = 3", DueDate = DateTime.Today };
            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);
            wService.AddOrUpdate(wItem3);

            wService.SortByDueDate();
            var wActualIds = wService.GetItems(null).Select(x => x.Id).ToArray();

            Assert.That(wActualIds, Is.EqualTo(new[] { 3, 1, 2 }));
        }

        /// <summary>
        /// SortByAddedOrderで、複数のアイテムをソートしたとき、追加順ソートされること
        /// </summary>
        [Test]
        public void SortByAddedOrder_Idが異なる複数のアイテムをソートしたとき_リストがIdの昇順に書き変わる() {
            var wService = new TodoService();
            var wItem1 = new TodoItem { Title = "Id = 1", DueDate = DateTime.Today.AddDays(1) }; 
            var wItem2 = new TodoItem { Title = "Id = 2", DueDate = DateTime.Today.AddDays(2) };
            var wItem3 = new TodoItem { Title = "Id = 3", DueDate = DateTime.Today };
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
        #endregion
    }
}