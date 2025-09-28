using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;


namespace IK.ForAdmin
{
    public partial class NewTest : Window
    {
        public NewTest()
        {
            InitializeComponent();
            Discipline.ItemsSource = MainWindow.GTE.Дисциплины.Select(u => u.Название).ToArray();
        }

        private void SavrTest_Click(object sender, RoutedEventArgs e)
        {
            var disc = MainWindow.GTE.Дисциплины.First(u => u.Название == (string)Discipline.SelectedItem);
            if (Discipline.ItemsSource != null && TestName.Text.Trim() != null)
            {
                Название_тестов test = new Название_тестов()
                {
                    Название_теста = TestName.Text.Trim(),
                    Код_Дисциплины = disc.Код
                };
                MainWindow.GTE.Название_тестов.Add(test);
                MainWindow.GTE.SaveChanges();
                MessageBox.Show("Данные сохранены", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
                MessageBox.Show("Заполните поля", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void TestName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!Regex.IsMatch(((TextBox)sender).Text, @"^[а-яА-ЯёЁ]+$"))
            {
                try
                {
                    ((TextBox)sender).Text = ((TextBox)sender).Text.Remove(((TextBox)sender).Text.Length - 1);
                }
                catch { }
            }
        }
    }
}
