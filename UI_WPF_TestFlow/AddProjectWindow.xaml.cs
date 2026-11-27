using BL;
using DAL;
using System;
using System.Windows;

namespace UI_WPF_TestFlow
{
    public partial class AddProjectWindow : Window
    {
        public AddProjectWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newProject = new Projects
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                var bl = new ProjectsBL();
                bl.AddProject(newProject);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void txtDescription_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}