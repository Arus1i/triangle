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

namespace Triangle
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
        
        private void Baton_Click(object sender, RoutedEventArgs e)
        {
            double a, b, c;
            if (double.TryParse(num_.Text, out a) && double.TryParse(num_2.Text, out b) && double.TryParse(num_3.Text, out c))
            {
                if (a + b < c || a + c < b || b + c < a)
                {
                    
                    MessageBox.Show("Такого треугольника не существует");
                }
                else if (a == b && b == c && a == c)
                {
                   
                    MessageBox.Show("Треугольник равносторонний");
                }
                else if (a == b || b == c || a == c)
                {
                    
                    MessageBox.Show("Треугольник равнобедренный");
                }
                else
                {
                   
                    MessageBox.Show("Треугольник разносторонний");
                }
            }
            else 
            {
                MessageBox.Show("Ошибка!!!");
            }
        }
    }
}