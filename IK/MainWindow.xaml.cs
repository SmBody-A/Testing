using IK.ForAdmin;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IK
{
    //Проект модульного теста
    public partial class MainWindow : Window
    {
        public static GeneralTestEntities GTE = new GeneralTestEntities();
        string path = Environment.CurrentDirectory.Replace(@"bin\Debug", @"Images\");
        private bool hide = true; //Спрятать пароль
        private bool Emptyness = true; //Заполненность
        public static Пользователь User; //Вошедший пользователь

        public MainWindow()
        {
            InitializeComponent();
        }

        //Метод вывода ошибки
        public static void ErrorText(string str) =>
            MessageBox.Show(str, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        
        //Показать-Скррыь пароль
        private void ShowHide_Click(object sender, RoutedEventArgs e)
        {
            //Если TextBox скрыт
            if (hide)
            {
                TextPass.Text = PassPass.Password;
                PassPass.Password = "";                   
                PassPass.Visibility = Visibility.Hidden;
                TextPass.Visibility = Visibility.Visible;
                ShowHide.Background = new ImageBrush(new BitmapImage(new Uri(path + "eyeO.png")));
            }
            else
            {
                PassPass.Password = TextPass.Text;
                TextPass.Text = "";
                TextPass.Visibility = Visibility.Hidden;
                PassPass.Visibility = Visibility.Visible;
                ShowHide.Background = new ImageBrush(new BitmapImage(new Uri(path + "eyeClo.png")));
            }
            hide = !hide;
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string pass = "";
            if (hide)
                pass = PassPass.Password;
            else
                pass = TextPass.Text;

            Пользователь user = GTE.Пользователь.FirstOrDefault(u => u.Логин == Login.Text);
            if (user != null)
            {
                if (user.Пароль == pass)
                {
                    User = user;
                    if (user.Код_Роли == 1)
                    {
                        MenuAdmin menu = new MenuAdmin();
                        menu.Show();
                    }
                    else
                    {
                        PanelP PP = new PanelP();
                        PP.Show();
                    }            
                    this.Close();
                }
                else
                    ErrorText("Неверный пароль");
            }
            else
                ErrorText("Такого пользователя не существует");
        }


        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            foreach (var ctl in Registr.Children)
            {
                if (ctl.GetType() == typeof(TextBox))
                    ((TextBox)ctl).Text = "";
            }
        }

        //Проверка логина на совпадение
        private void Registration_Click(object sender, RoutedEventArgs e)
        {
            foreach (var ctl in Registr.Children)
            {
                if (ctl.GetType() == typeof(TextBox))
                {
                    if(((TextBox)ctl).Text == "")
                        Emptyness = false;
                }
                   
            }
            if (Emptyness)
            {
                if (FirstPass.Text.Equals(NextPass.Text) && FirstPass.Text.Length >= 6)
                {
                    if (GTE.Пользователь.FirstOrDefault(u => u.Логин == Login1.Text) != null)
                        ErrorText("Такой логин уже занят");
                    else
                    {
                        Пользователь User = new Пользователь()
                        {
                            Фамилия = SecName.Text,
                            Имя = Name.Text,
                            Отчество = SurName.Text,
                            Логин = Login1.Text,
                            Пароль = FirstPass.Text,
                            Код_Роли = 2
                        };
                        GTE.Пользователь.Add(User);
                        GTE.SaveChanges();
                        MessageBox.Show("Пользователь Добавлен");
                        Emptyness = true;
                    }
                }
                else
                    ErrorText("Пароли не совпадают\nили короче 6 символов");
                
            }
            else
                ErrorText("Не все поля заполнены");
            
        }

        private void Registrat_Click(object sender, RoutedEventArgs e) =>
            Menu.SelectedIndex = 1;
    }
}
