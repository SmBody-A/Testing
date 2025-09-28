using System.Windows;

namespace IK.ForAdmin
{
    public partial class MenuAdmin : Window
    {
        public MenuAdmin()
        {
            InitializeComponent();
        }

        private void ShowUsers_Click(object sender, RoutedEventArgs e)
        {
            AllShow ALS = new AllShow();
            ALS.Show();
            this.Close();
        }

        private void TestShow_Click(object sender, RoutedEventArgs e)
        {
            TestChanger TC = new TestChanger();
            TC.Show();
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult res = MessageBox.Show("Вы уверены?", "Преудпреждение", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if(res == MessageBoxResult.OK)
            {
                MainWindow MW = new MainWindow();
                MW.Show();
                this.Close();
            }
        }
    }
}
