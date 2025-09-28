using System;
using System.Windows;
using Word = Microsoft.Office.Interop.Word;

namespace IK
{
    public partial class Result : Window
    {
        public Result()
        {
            InitializeComponent();
            Mark.Text = ""+ Tasks.result;
            if (Tasks.result > 50)
            {
                Word.Document Doc = null;
                Word.Application app = new Word.Application();  //Для присваивания док-а
                string Path = Environment.CurrentDirectory.ToString() + @"\Шаблон.docx"; //Путь до док-а
                Doc = app.Documents.Add(Path); //Добавляем шаблон; () - новый док
                Doc.Activate();

                Word.Bookmarks BookMark = Doc.Bookmarks; //Все закладки
                Word.Range range; //Конкретная закладка

                string[] data = new string[4] {
                                Testing.choosen.Название_теста,
                                ", "+ MainWindow.User.Фамилия + " " + MainWindow.User.Имя[0] + ". " + MainWindow.User.Отчество[0],
                                ""+Tasks.result,
                                DateTime.Now.ToString(@"MM\/dd\/yyyy HH:mm")
                                };
                int i = 0;

                //Проходимся по всем Закладкам и выдаем из значения из массива
                foreach (Word.Bookmark mark in BookMark)
                {
                    range = mark.Range;
                    range.Text = data[i];
                    i++;
                }

                //Куда сохраняет
                Doc.SaveAs2(Environment.CurrentDirectory.ToString() + @"\Грамота " + ".docx");
                Doc.Close();
                Doc = null;
                //Закрываем, обнуляем

                //Заносим двынные в БД
                MessageBox.Show("Грамота создан", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void NextBut_Click(object sender, RoutedEventArgs e)
        {
            PanelP PP = new PanelP();
            PP.Show();
            this.Close();
        }
    }
}
