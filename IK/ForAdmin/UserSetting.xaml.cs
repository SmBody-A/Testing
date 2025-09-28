using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;


namespace IK.ForAdmin
{
    public partial class UserSetting : Window
    {
        Пользователь User;
        List<Результаты> checkres;


        public UserSetting(Пользователь user)
        {
            User = MainWindow.GTE.Пользователь.FirstOrDefault(u => u.Логин == user.Логин);
            InitializeComponent();
            Surname.Text = user.Фамилия;
            Name.Text = user.Имя;
            Patronim.Text = user.Отчество;
            Login.Text = user.Логин;
            Pass.Text = user.Пароль;

            Subject.ItemsSource = MainWindow.GTE.Название_тестов.Select(u => u.Название_теста).ToArray();

            string[] discip = MainWindow.GTE.Дисциплины.Select(u => u.Название).ToArray();
            Role.ItemsSource = MainWindow.GTE.Роли.Select(u => u.Роль).ToArray();
            Role.SelectedValue = MainWindow.GTE.Роли.First(u => u.Код == user.Код_Роли).Роль;

            if (MainWindow.User.Код_Роли != 1)
                Role.Visibility = Visibility.Hidden;            
            if (MainWindow.User.Код != user.Код)
                Pass.IsEnabled = false;
            else
                Role.IsEnabled = false;

            CreatePlot();


        }

        private void SaveData_Click(object sender, RoutedEventArgs e)
        {
            bool IsFill = true;
            foreach(var control in UserData.Children)
            {
                if(control is TextBox tb)
                {
                    if (String.IsNullOrWhiteSpace(tb.Text))
                    {
                        IsFill = false;
                        break;
                    }
                }
                if (control is ComboBox CB)
                {
                    if (String.IsNullOrWhiteSpace(CB.SelectedItem.ToString()))
                    {
                        IsFill = false;
                        break;
                    }
                }
            }

            if (IsFill)
            {
                User.Фамилия = Surname.Text;
                User.Имя = Name.Text;
                User.Отчество = Patronim.Text;
                User.Логин = Login.Text;
                User.Пароль = Pass.Text;
                User.Код_Роли = MainWindow.GTE.Роли.First(u=>u.Роль == (string)Role.SelectedItem).Код;
                MessageBox.Show("Данные изменены", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                MainWindow.GTE.SaveChanges();
            }
            else
                MainWindow.ErrorText("Заполните поля!");
            
        }

        private void Check_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(!Regex.IsMatch(((TextBox)sender).Text, @"^[а-яА-ЯёЁ]+$"))
            {
                try 
                {
                    ((TextBox)sender).Text = ((TextBox)sender).Text.Remove(((TextBox)sender).Text.Length - 1);
                }
                catch { }
                
            }
        }

        private void LogPas_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!Regex.IsMatch(((TextBox)sender).Text, @"^[a-zA-Zа-яА-Я\d]+$"))
            {
                try
                {
                    ((TextBox)sender).Text = ((TextBox)sender).Text.Remove(((TextBox)sender).Text.Length - 1);
                }
                catch { }

            }
        }

        



        private void MyComboContextChanged(object sender, SelectionChangedEventArgs e)=>
            CreatePlot();


        private void CreatePlot()
        {
            // Очищаем предыдущий график полностью, включая легенду
            MyPlot.Plot.Clear();
            MyPlot.Plot.Legend.ManualItems.Clear(); // Очищаем ручные элементы легенды

            // Получаем отфильтрованные результаты
            checkres = MainWindow.GTE.Результаты.Where(u => u.Код_Пользователя == User.Код).ToList();

            // Применяем фильтры
            if (DataAfter.SelectedDate != null)
                checkres = checkres.Where(u => u.Дата_Прохождения >= DataAfter.SelectedDate).ToList();

            if (DataBefore.SelectedDate != null)
                checkres = checkres.Where(u => u.Дата_Прохождения <= DataBefore.SelectedDate).ToList();

            if (Subject.SelectedItem != null)
            {
                int subj = MainWindow.GTE.Название_тестов
                    .First(u => u.Название_теста == Subject.SelectedItem.ToString()).Код;
                checkres = checkres.Where(u => u.Код_Теста == subj).ToList();
            }

            // Группируем по датам
            var groupedByDate = checkres
                .GroupBy(r => r.Дата_Прохождения.Value.Date)
                .OrderBy(g => g.Key)
                .ToList();

            if (!groupedByDate.Any())
            {
                MyPlot.Refresh();
                return;
            }

            // Получаем все уникальные тесты
            var allTests = checkres
                .Select(r => r.Код_Теста)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            var palette = new ScottPlot.Palettes.Category20();

            // Создаем коллекцию для столбцов
            var bars = new List<ScottPlot.Bar>();
            var groupPositions = new List<double>();
            var groupLabels = new List<string>();

            // Для каждой даты создаем группу
            for (int dateIndex = 0; dateIndex < groupedByDate.Count; dateIndex++)
            {

                //(начальная позиция) + номер_группы * (количество_тестов + 1)
                double groupCenter = 1 + (dateIndex * (allTests.Count + 1));

                //Перебираем все тесты внутри даты
                for (int testIndex = 0; testIndex < allTests.Count; testIndex++)
                {
                    // Получаем ID текущего теста из списка всех тестов
                    var testId = allTests[testIndex];

                    //  оставляем к текущему тесту
                    var results = groupedByDate[dateIndex].Where(r => r.Код_Теста == testId).ToList();

                    // Если для этой даты нет результатов по тесту - пропускаем 
                    if (!results.Any()) continue;

                    //Рассчитываем средний балл по тесту в этой группе
                    double value = results.Average(r => (double)r.Баллы);

                    // =============================================

                    bars.Add(new ScottPlot.Bar
                    {
                        Position = groupCenter + testIndex, 
                        Value = value,                     
                        FillColor = palette.GetColor(testIndex), 
                        Label = MainWindow.GTE.Название_тестов  
                            .First(t => t.Код == testId).Название_теста
                    });
                }

                // Подготовка подписей для оси X
                groupPositions.Add(groupCenter + (allTests.Count - 1) / 2.0);

                // Добавляем подпись в формате "дд.ММ.гггг" (например, "15.10.2023")
                groupLabels.Add(groupedByDate[dateIndex].Key.ToString("dd.MM.yyyy"));
            }

            // Добавляем все столбцы
            if (bars.Any())
            {
                MyPlot.Plot.Add.Bars(bars.ToArray());
            }

            // Настраиваем легенду (автоматически из меток столбцов)
            MyPlot.Plot.Legend.IsVisible = true;
            MyPlot.Plot.Legend.Alignment = ScottPlot.Alignment.UpperRight;

            // Настраиваем подписи групп на оси X
            if (groupPositions.Any())
            {
                var ticks = groupPositions.Select((pos, idx) =>
                    new ScottPlot.Tick(pos, groupLabels[idx])).ToArray();

                MyPlot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
            }

            MyPlot.Plot.Axes.Bottom.MajorTickStyle.Length = 0;
            MyPlot.Plot.HideGrid();
            MyPlot.Plot.Axes.Bottom.Label.Text = "Дата тестирования";
            MyPlot.Plot.Axes.Left.Label.Text = "Средний балл";
            MyPlot.Plot.Axes.Margins(bottom: 0, left: 0.1);

            // Обновляем график
            MyPlot.Refresh();
        }



        private void DataAfter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            CreatePlot();
        }

        private void DataBefore_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            CreatePlot();
        }
    }
}
