using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BL;

namespace UI_WPF_TestFlow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadProjects()
        {
            // Load projects from the business logic layer into the grid
            dgAllProject.ItemsSource = new ProjectsBL().GetProjects();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProjects();
        }

        private void BtnOpenAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddProjectWindow
            {
                Owner = this
            };

            if (addWindow.ShowDialog() == true)
            {
                LoadProjects();
            }
        }
    }
}