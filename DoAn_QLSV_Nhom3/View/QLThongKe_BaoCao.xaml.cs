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

namespace DoAn_QLSV_Nhom3.View
{
    /// <summary>
    /// Interaction logic for QLThongKe_BaoCao.xaml
    /// </summary>
    public partial class QLThongKe_BaoCao : Window
    {
        public QLThongKe_BaoCao()
        {
            InitializeComponent();
            Loaded += QLThongKe_BaoCao_Loaded;
        }

        ViewModel.ThongKe_BaoCaoModelView model = new ViewModel.ThongKe_BaoCaoModelView();
        Model.QLSinhVienEntities db = new Model.QLSinhVienEntities();

        private void QLThongKe_BaoCao_Loaded(object sender, RoutedEventArgs e)
        {
            cb_Lop.ItemsSource = db.LOP.Select(l => l.TenLop).Distinct().ToList();
            cb_Mon.ItemsSource = db.MONHOC.Select(m => m.TenMon).Distinct().ToList();

            cb_NamHoc.ItemsSource = new List<string> { "2020-2021", "2021-2022", "2022-2023", "2023-2024", "2024-2025" };
            cb_HocKy.ItemsSource = new List<string> { "Học Kì 1", "Học Kì 2", "Học Kì Hè" };

            cb_Lop.SelectedIndex = -1;
            cb_Mon.SelectedIndex = -1;
            cb_NamHoc.SelectedIndex = -1;
            cb_HocKy.SelectedIndex = -1;
        }

        private void Button_Xem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lop = cb_Lop.SelectedItem as string;
                string mon = cb_Mon.SelectedItem as string;
                string namHoc = cb_NamHoc.SelectedItem as string;
                string hocKyStr = cb_HocKy.SelectedItem as string;

                if (string.IsNullOrEmpty(lop) || string.IsNullOrEmpty(mon) || string.IsNullOrEmpty(namHoc) || string.IsNullOrEmpty(hocKyStr))
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int hocKy = 0;
                if (hocKyStr.Contains("1")) hocKy = 1;
                else if (hocKyStr.Contains("2")) hocKy = 2;
                else hocKy = 3; 

                var data = model.ThongKe(lop, mon, namHoc, hocKy);

                if (data.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu phù hợp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DG_Report.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Xuat_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xuất Excel đang phát triển...");
        }

        private void Button_In_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng In báo cáo đang phát triển...");
        }


        private void Button_Thoat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
