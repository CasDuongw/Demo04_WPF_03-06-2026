using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Demo4_01
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        // THIẾT KẾ MÀN HÌNH LOGIN
        // GỒM 2 Ô ĐỂ NHẬP EMAIL VÀ PASSWORD
        // 2 NÚT LOGIN, EXIT
        public LoginWindow()
        {
            InitializeComponent();
        }


        // ĐÂY LÀ HÀM XỬ LÝ SỰ KIỆN BAASM NÚT EXIT
        // CODE NÀY TỰ ĐỘNG SINH RA
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            // HỎI TRƯỚC KHI THOÁT
            // ĐỂ THÔNG BÁO CHO NGƯỜI DÙNG => MESSAGEBOX ( GIỐNG NHƯ CONSOLE TRONG CONSOLE APP)
            // TRONG MESSAGEBOX CÓ HÀM SHOW() ( GIỐNG HÀM WRITELINE())
            // HÀM NÀY CÓ MỘT SỐ THAM SỐ QUAN TRONG NHƯ SAU
            // - string: NỘI DUNG CỦA THÔNG BÁO
            // - string: TIÊU ĐỀ CỦA THÔNG BÁO
            // - enum: CÁC LOẠI NÚT BẤM
            // - enum: CÁC LOẠI ICON
            // XỬ LÝ NÚT BẤM MÀ NGƯỜI DÙNG CHỌN
            var result = MessageBox.Show("BẠN CÓ MUỐN THOÁT KHÔNG?",
                "CẢNH BÁO", MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if(result == MessageBoxResult.Yes)
            {
                // THOÁT ỨNG DỤNG
                Application.Current.Shutdown();
            }
            
            
        }

        // TÊN HÀM = TÊN CONTROL_TÊN SỰ KIỆN
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            // LẤY ĐƯỢC THÔNG TIN NGƯỜI DÙNG NHẬP
            string email = txtEmail.Text;
            string password = txtPassword.Password;
            // NẾU NHẬP ĐÚNG admin@gmail.com:123456
            if(email =="admin@gmail.com" && password == "123456")
            {
                // MỞ MÀN HÌNH MAINWINDOW
                // THỰC CHẤT LÀ KHỞI TẠO ĐỐI TƯỢNG MAINWINDOW
                // RỒI DÙNG HÀM SHOW() ĐỂ HIỆN THỊ
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                // ĐÓNG CỬA SỔ LOGINWINDOW
                // THỰC CHẤT LÀ GỌI HÀM CLOSE()
                this.Close();
                // NGOÀI Close(), CÒN CÓ Hide()
            } else
            {
                MessageBox.Show("Wrong Email or Password", 
                    "Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Warning);
            }

        }



        // CHỨC NĂNG KHI BẤM NÚT EXIT THÌ THOÁT ỨNG DỤNG
        // => TẠO RA EVENT KHI BẤM NÚT EXIT
        // => ĐỂ TẠO RA DUCOJW SỰ KIỆN
        // B1: ĐẶT TÊN CHO NÚT EXIT BẰNG THUỘC TÍNH Name HOẶC x:Name 
        // B2: NHẤN 2 LẦN VÀO NÚT EXIT ĐỂ TỰ ĐỘNG TẠO RA SỰ KIỆN MẶC ĐỊNH CHO CONTROL ĐÓ
        // VD: BUTTON ==> CLICK. TEXTBOX ==> TEXTCHANGE

        // CHỨC NĂNG 2: KHI BẤM NÚT LOGIN
        // NHẬP ĐÚNG: admin@gmail.com 123456
        // THÌ CHUYỂN QUA MÀN HÌNH MAINWINDOW
    }
}
