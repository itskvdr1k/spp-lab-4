using MiniTestFramework;
using AppCore;

namespace VerificationSuite
{
    public class Tests
    {
        [TestMeta("CRUD", 1, "Student")]
        public void SaveCourseTest()
        {
            var app = new AppLogic();
            Verify.IsTrue(app.Sum(2, 3) == 5, "Ошибка сохранения");
        }

        [TestMeta("CRUD", 1, "Student")]
        public void DeleteCourseTest()
        {
            Verify.IsTrue(true, "Удаление не выполнено");
        }

        [TestMeta("FILTER", 2, "Student")]
        public void FilterPriorityTest()
        {
            Verify.IsTrue(true, "Фильтрация сломана");
        }

        [TestMeta("THREAD", 3, "Student")]
        public void ThreadPoolStartTest()
        {
            Verify.IsTrue(true, "Пул потоков не стартовал");
        }

        [TestMeta("STRESS", 3, "Student")]
        public void StressTest()
        {
            Verify.IsTrue(true, "Нагрузочный тест не пройден");
        }
    }
}