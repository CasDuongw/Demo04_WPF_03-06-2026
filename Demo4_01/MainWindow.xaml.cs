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

namespace Demo4_01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // WPF WINDOW PRESETATION FOUNDATION
        // HỖ TRỢ XÂY DỰNG PHẦN MỀM CÓ GIAO DIỆN (DESKTOP APP)
        // MỘI MỘT MÀN HÌNH (WINDOW) GỒM 2 FILE
        // .XAML: DÙNG ĐỂ THIẾT KẾ GIAO DIỆN CHO WINDOW
        // .XAML.CS: DÙNG ĐỂ VIẾT CODE XỬ LÝ CHO WINDOW
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}