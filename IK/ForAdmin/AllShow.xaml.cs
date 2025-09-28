using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace IK.ForAdmin
{
    public partial class AllShow : Window
    {
        Dictionary<Название_тестов, double> counter = new Dictionary<Название_тестов, double>();
        public AllShow()
        {
            InitializeComponent();
            PeopleShow.ItemsSource = MainWindow.GTE.Пользователь.ToList();
  

            //Перебираю словарь
            int num = 0;
            int count = 0;
            foreach (Название_тестов test in MainWindow.GTE.Название_тестов)
            {
                foreach (Результаты res in MainWindow.GTE.Результаты)
                {
                    if (res.Код_Теста == test.Код)
                    {
                        num += (int)res.Баллы;
                        count++;
                    }
                        
                }
                if (count > 0) 
                    counter.Add(test, Math.Round((float)num/(float)count,2));
                num = 0;
                count = 0;
            }
            CreatePlot();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MenuAdmin MA = new MenuAdmin();
            MA.Show();
            this.Close();
        }

        private void CheckUser_Click(object sender, RoutedEventArgs e)
        {
            UserSetting US = new UserSetting(PeopleShow.SelectedItem as Пользователь);
            US.ShowDialog();
            PeopleShow.ItemsSource = MainWindow.GTE.Пользователь.ToList();
        }

        //Фильтр по логину
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(LoginTBox.Text == "")
                PeopleShow.ItemsSource = MainWindow.GTE.Пользователь.ToList();
            else
                PeopleShow.ItemsSource = MainWindow.GTE.Пользователь.Where(u => u.Логин.Contains(LoginTBox.Text)).ToList();
        }


        private void CreatePlot()
        {
            int pos = 1;
            foreach (KeyValuePair<Название_тестов, double> entry in counter)
            {
                if (counter[entry.Key] > 0)
                {
                    var elem = MyPlot.Plot.Add.Bar(position: pos, value: counter[entry.Key]);
                    pos++;
                    elem.LegendText = entry.Key.Название_теста;
                }
                
            }
            MyPlot.Plot.Axes.Bottom.MajorTickStyle.Length = 0;
            MyPlot.Plot.HideGrid();

            MyPlot.Plot.Axes.Margins(bottom: 0);
            MyPlot.Plot.ShowLegend(Edge.Right);
            MyPlot.Refresh();
        }

    }
}
