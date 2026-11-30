using Microsoft.Win32;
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

namespace ChosenFileApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void FileOpen_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog ofd = new OpenFileDialog()
        {
            Title = "Choose a file.", Filter =
            "Text files (*.txt, *.csv)|*.txt;*.csv|" +
            "Image files (*.jpeg, *.jpg, *.png, *.gif)|*.jpeg;*.jpg;*.png;*.gif|" +
            "Data files (*.csv, *.xml, *.json)|*.csv;*.xml;*.json|" +
            "Python code files (*.py)|*.py"
        };

        //using a variable so that the ShowDialog() method is only called once rather than in both the if and the elseif clauses
        bool? showDialog = ofd.ShowDialog();
        if (showDialog == true)
        {
            string file = ofd.FileName;
            MessageBox.Show(file, "File chosen!");
        }
        else if (showDialog == false)
        {
            MessageBox.Show("No file chosen!");
        }
    }
}