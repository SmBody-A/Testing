using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace IK
{

    public partial class Tasks : Window
    {
        GeneralTestEntities GTE = new GeneralTestEntities();
        public DispatcherTimer timer;
        RadioButton rdb;


        TimeSpan time = new TimeSpan(0, 0, 15);//Таймер
        TimeSpan end = new TimeSpan(0, 0, 0);
        int numquest = 1; //Номера тестов
        int numball = 0; //Количество баллов
        int testlen;//Количество вопросов в тесте
        public static int result;
        string RightAnsw;

        //Списко всех вопросов в тесте
        List<Тест> testing;

        public Tasks()
        {
            InitializeComponent();
            testing = GTE.Тест.Where(u => u.Код_Названия == Testing.choosen.Код).ToList();
            RdbTBlock1.Text = testing[numquest - 1].Вариант1;
            RdbTBlock2.Text = testing[numquest - 1].Вариант2;
            RdbTBlock3.Text = testing[numquest - 1].Вариант3;

            testlen = testing.Count;
            //Вопроссы и баллы
            NumQuest.Text = $"{numquest}/{testlen}";
            NumBall.Text = $"{numball}/{testlen}";

            //Заголовок и таймер
            TestName.Text = Testing.choosen.Название_теста;
            TestTime.Text = time.ToString(@"mm\:ss");

            //Тестовая часть
            QuestChange(numquest);

            timer = new DispatcherTimer();
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Start();
        }

        //Проверка на невыбранный ответ
        private void NextQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (numquest < testlen)
            {     
                CheckQuest();

                NumBall.Text = $"{numball}/{testlen}";
                numquest++;
                QuestChange(numquest);
            }
            else
                Exit();
        }

        private async void CheckQuest()
        {   // Блокируем UI
            this.IsEnabled = false;

            RightAnsw = "" + testing.First(
                    u => u.Номер_вопроса == numquest).Ответ;
            //Обращаемся к TextBox внутри RadioButton
            if (rdb.Content is TextBlock rb1)
            {
                if (rdb.Name.Contains(RightAnsw))
                {
                    rb1.Foreground = Brushes.Green;
                    numball++;
                }
                else
                    rb1.Foreground = Brushes.Red;

                await Task.Delay(1500);
                rb1.Foreground = Brushes.White;
            }

            // Разблокируем UI
            this.IsEnabled = true;
        }

        
        private void timer_Tick(object sender, EventArgs e)
        {
  
            if (time > end)
            {
                time -= new TimeSpan(0, 0, 1); 
                TestTime.Text = time.ToString(@"mm\:ss");
            }
            else
            {
                Exit();
                this.Close();
            }    

        }

        private void QuestChange(int num)
        {
            NumQuest.Text = $"{num}/{testlen}";
            TextQuest.Text = testing[num - 1].Вопрос;
            RdbTBlock1.Text = testing[num - 1].Вариант1;
            RdbTBlock2.Text = testing[num - 1].Вариант2;
            RdbTBlock3.Text = testing[num - 1].Вариант3;
        }

        private void Exit()
        {
            timer.Stop();
            CheckQuest();
            MessageBox.Show("Вы прошли тест!", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
            result = Convert.ToInt16((double)numball / (double)testlen * 100);
            int mark = 2;

            if (result > 50)
                mark = 3;
            if (result >= 70)
                mark = 4;
            if (result >= 90)
                mark = 5;

            Результаты OurRes = new Результаты()
            {
                Код_Теста = Testing.choosen.Код,
                Код_Пользователя = MainWindow.User.Код,
                Баллы = result,
                Оценка = mark,
                Дата_Прохождения = DateTime.Now
            };
            MainWindow.GTE.Результаты.Add(OurRes);
            MainWindow.GTE.SaveChanges();
            Result res = new Result();
            res.Show();
            this.Close();
        }

        private void Radio_Checked(object sender, RoutedEventArgs e) =>
            rdb = (RadioButton)sender;
   
    }
}
