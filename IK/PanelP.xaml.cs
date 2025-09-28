using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace IK
{
    public partial class PanelP : Window
    {
        public PanelP()
        {
            InitializeComponent();
            TestChoose.ItemsSource = MainWindow.GTE.Название_тестов.Select(u => u.Название_теста).ToList();
        }
        

        private void TestShow_Click(object sender, RoutedEventArgs e)
        {
            Testing TT = new Testing();
            TT.Show();
            this.Hide();
        }

        private void TestChoose_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResList.Items.Clear();
            Название_тестов test = MainWindow.GTE.Название_тестов.FirstOrDefault(u => u.Название_теста == (string)TestChoose.SelectedItem);
            List<Результаты> results = MainWindow.GTE.Результаты.Where(u => u.Код_Пользователя == MainWindow.User.Код
               && u.Код_Теста == test.Код).ToList();

            if (results.Count > 0)
            {
                foreach (var result in results)
                {
                    ResList.Items.Add(TestChoose.SelectedItem + "/ Результаты: " + result.Оценка + "/ Баллы: " + result.Баллы
                        + "/ Дата: " + ((DateTime)result.Дата_Прохождения).ToShortDateString() + "/ Время: "
                        + ((DateTime)result.Дата_Прохождения).ToShortTimeString());
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow MW = new MainWindow();
            MW.Show();
            this.Close();
        }
    }
}
