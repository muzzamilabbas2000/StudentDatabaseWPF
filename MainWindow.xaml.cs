using StudentDatabaseWPF.View;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;
using System.Xml.Linq;

namespace StudentDatabaseWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Database db;

        public MainWindow()
        {
            InitializeComponent();
            db = new Database();

            List<Student> list = new List<Student>();

            

            studentDataGrid.ItemsSource = db.selectQuery() ;
          

        }

        private void registerBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                db.insertQuery(studentName.Text, Int32.Parse(regNumber.Text), department.Text, degreeTitle.Text, batch.Text, float.Parse(CGPA.Text));
                studentDataGrid.ItemsSource = db.selectQuery();
                clearForm();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void clearForm()
        {
            studentName.Text = string.Empty;
            regNumber.Text = string.Empty;
            department.Text = string.Empty;
            degreeTitle.Text = string.Empty;
            batch.Text = string.Empty;
            CGPA.Text = string.Empty;
        }

        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            Student student = (Student)studentDataGrid.SelectedItem;
            db.deleteQuery(student.RegNumber);
            studentDataGrid.ItemsSource = db.selectQuery();
        }

        private void updateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (studentDataGrid.SelectedItem != null)
            {
                Student student = (Student)studentDataGrid.SelectedItem;
                UpdateWindow window = new UpdateWindow(student);
                window.ShowDialog();
                studentDataGrid.ItemsSource = db.selectQuery();
               
            }
           
        }

        public void func()
        {
            studentDataGrid.ItemsSource = db.selectQuery();

        }

    }
}