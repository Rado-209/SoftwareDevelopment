using System.Text.Json;
using ToDoManager1;

namespace TodoManager.Tests
{
    [TestFixture]
    public class Tests
    {

        private TodoItem todo;
        [SetUp]
        public void Setup()
        {
            todo = new TodoItem(1, "Учебна задача", "", DateTime.Today);
        }

        [TestCase("")]
        [TestCase("  ")]
        [TestCase("A")]
        [TestCase(" A ")]
        [TestCase("Ab")]

        public void Title_WhenInvalid_ThrowArgumentException(string title)
        {
            Assert.Throws<ArgumentException>(() => todo.Title = title);
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(-10)]

        public void Id_WhenIvalid_ThrowArgumentException(int id)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () =>
                {
                    new TodoItem(id, "Учебна задача", "", DateTime.Today);
                }
                );
        }


        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]
        public void Deserialise_WithDifferentDueDates_PreserversCompletionStatus(int dayFromToday, bool SavedStatus, bool expectedStatus)
        {
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = SavedStatus
            });

            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);

            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }
    }
}