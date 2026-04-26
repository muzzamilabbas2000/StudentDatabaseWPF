using System.Windows;
using static StudentDatabaseWPF.Student;

namespace StudentDatabaseWPF.View
{
    /// <summary>
    /// Interaction logic for UpdateWindow.xaml
    /// </summary>
    public partial class UpdateWindow : Window
    {
        public UpdateWindow(Student student)
        {
            InitializeComponent();
            studentName.Text = student.Name;
            regNumber.Text = student.RegNumber.ToString();
            department.Text = student.Department;
            degreeTitle.Text = student.DegreeTitle;
            batch.Text = student.Batch;
            CGPA.Text = student.CGPA.ToString();
        }

      

        private void updateBtn_Click(object sender, RoutedEventArgs e)
        {
            if(studentName.Text != string.Empty && department.Text != string.Empty && degreeTitle.Text != string.Empty
                && batch.Text != string.Empty && CGPA.Text != string.Empty) 
            {
                Database db = new Database();
                db.updateQuery(studentName.Text, Int32.Parse(regNumber.Text), department.Text, degreeTitle.Text, batch.Text, float.Parse(CGPA.Text));
                this.Close();
                Application.Current.MainWindow.Show();
            }
        }
    }
}
