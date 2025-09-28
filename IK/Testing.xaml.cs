using System.Linq;
using System.Windows;

namespace IK
{
    public partial class Testing : Window
    {
        GeneralTestEntities GTE = new GeneralTestEntities();
        public Testing()
        {
            InitializeComponent();
            TestToStart.ItemsSource = GTE.Название_тестов.Select(u => u.Название_теста).ToList();
        }
        public static Название_тестов choosen; //сохранить выбранный тест


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow MW = new MainWindow();
            MW.Show();
            this.Close();
        }

        private void GoTest_Click(object sender, RoutedEventArgs e)
        {
            if (TestToStart.SelectedItem != null)
            {
                choosen = GTE.Название_тестов.FirstOrDefault(u => u.Название_теста == (string)TestToStart.SelectedItem);
                if(GTE.Тест.FirstOrDefault(u => u.Код_Названия == choosen.Код) == null)               
                    MessageBox.Show("Тест пока не готов", "Сообщение!", MessageBoxButton.OK, MessageBoxImage.Hand);
                else
                {
                    Tasks TS = new Tasks();
                    TS.Show();
                    this.Close();
                }
            }
            else
                MainWindow.ErrorText("Выберите тест");

        }
    }
}
