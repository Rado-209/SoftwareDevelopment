using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoManager1;
using NUnit.Framework;

namespace TodoManager.Tests
{
    [TestFixture]
    internal class TodoService_Test
    {
        private string filePath;
        
        private TodoService service;

        [SetUp]
        public void SetUp()
        {
            filePath = "test-todo.json";

            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            FileStorage repo = new FileStorage(filePath);
            service = new TodoService(repo); 

        }

        [TearDown]
        public void TearDown()
        {
            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        [Test]
        public void Add_WhenDataValid_AddTodos()
        {
            service.Add("Учебна задача", "математика", DateTime.Today.AddDays(1));

            var todos = service.GetAll();

            Assert.That(todos.Count, Is.EqualTo(1));
            Assert.That(todos[0].Title, Is.EqualTo("Учебна задача"));
            Assert.That(todos[0].Id, Is.EqualTo(1));
        }
    }
}
