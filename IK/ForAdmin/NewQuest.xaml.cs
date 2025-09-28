using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;


namespace IK.ForAdmin
{
    /// <summary>
    /// Логика взаимодействия для NewQuest.xaml
    /// </summary>
    public partial class NewQuest : Window
    {
        public NewQuest()
        {
            InitializeComponent();

            if (TestChanger.ChanQuest != null)
            {
                Question.Text = TestChanger.ChanQuest.Вопрос;
                Var1.Text = TestChanger.ChanQuest.Вариант1;
                Var2.Text = TestChanger.ChanQuest.Вариант2;
                Var3.Text = TestChanger.ChanQuest.Вариант3;
                Answer.Text = ""+TestChanger.ChanQuest.Ответ;
            }
        }

        private void SavrQuest_Click(object sender, RoutedEventArgs e)
        {
            bool IsFill = true;
            foreach (var control in QuestParam.Children)
            {
                if (control is TextBox tb)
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
                if (TestChanger.ChanQuest == null)
                {
                    Тест Test = new Тест()
                    {
                        Код_Названия = TestChanger.testid,
                        Номер_вопроса = TestChanger.lastques + 1,
                        Вопрос = Question.Text,
                        Вариант1 = Var1.Text,
                        Вариант2 = Var2.Text,
                        Вариант3 = Var3.Text,
                        Ответ = Convert.ToInt32(Answer.Text)
                    };
                    MainWindow.GTE.Тест.Add(Test);
                }
                else
                {
                    TestChanger.ChanQuest.Вопрос = Question.Text;
                    TestChanger.ChanQuest.Вариант1 = Var1.Text;
                    TestChanger.ChanQuest.Вариант2 = Var2.Text;
                    TestChanger.ChanQuest.Вариант3 = Var3.Text;
                    TestChanger.ChanQuest.Ответ = Convert.ToInt32(Answer.Text);                 
                }
                
                MessageBox.Show("Данные изменены", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                MainWindow.GTE.SaveChanges();
                this.Close();
            }
            else
                MainWindow.ErrorText("Заполните поля!");
        }

        private void Answer_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!Regex.IsMatch(Answer.Text, @"[123]{1}") || Answer.Text.Length >1)
            {
                try
                {
                    Answer.Text = Answer.Text.Remove(Answer.Text.Length - 1);
                }
                catch { }
            }
        }
    }
}
