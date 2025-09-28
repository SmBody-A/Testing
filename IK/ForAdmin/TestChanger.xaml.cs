
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace IK.ForAdmin
{
   
    public partial class TestChanger : Window
    {
        public static int testid; //id теств
        public static int lastques; //id последнего вопроса
        public static Тест ChanQuest;
        public TestChanger()
        {
            InitializeComponent();
            TestNames.ItemsSource = MainWindow.GTE.Название_тестов.Select(u =>u.Название_теста).ToArray();
        }

        private void ChangeQuestion_Click(object sender, RoutedEventArgs e)
        {
            ChanQuest = TestShow.SelectedItem as Тест;
            //Окошко 5 пунктов
            NewQuest NQ = new NewQuest();
            NQ.ShowDialog();
            RefreshTable();
        }

        private void TestNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            testid = MainWindow.GTE.Название_тестов.First(u =>u.Название_теста == (string)TestNames.SelectedItem).Код;
            List<Тест> checkquest = MainWindow.GTE.Тест.Where(u => u.Код_Названия == testid).ToList();
            if (checkquest.Count > 0)
                lastques = (int)checkquest.Last().Номер_вопроса;
            else
                lastques = 0;
            RefreshTable();
        }

        private void AddQuest_Click(object sender, RoutedEventArgs e)
        {
            if (TestNames.SelectedItem != null)
            {
                ChanQuest = null;
                NewQuest NQ = new NewQuest();
                NQ.ShowDialog();
                RefreshTable();
              }
            else
                MainWindow.ErrorText("Выберите тест");
        }
        private void RefreshTable()=>
            TestShow.ItemsSource = MainWindow.GTE.Тест.Where(u => u.Код_Названия == testid).OrderBy(u => u.Номер_вопроса).ToList();

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
             MenuAdmin menuAdmin = new MenuAdmin();
             menuAdmin.Show();
             this.Close();
        }

        private void ContinTest_Click(object sender, RoutedEventArgs e)
        {
            Testing testing = new Testing();
            testing.Show();
            this.Close();
        }

        private void AddTest_Click(object sender, RoutedEventArgs e)
        {
            NewTest nt = new NewTest();
            nt.ShowDialog();
            TestNames.ItemsSource = MainWindow.GTE.Название_тестов.Select(u => u.Название_теста).ToArray();
        }
    }
}
