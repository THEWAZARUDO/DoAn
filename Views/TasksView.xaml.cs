using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.ComponentModel;
using System.Windows.Data;
using System.Linq;

namespace DoAn.Views
{
    public class TaskDemo
    {
        public string Title { get; set; }
        public string Subject { get; set; }
        public DateTime Deadline { get; set; }
        public string Priority { get; set; }
        public Brush PriorityBrush { get; set; }
        public string Status { get; set; }
    }

    public partial class TasksView : UserControl
    {
        // 1. Thêm từ khóa 'static' để danh sách không bị mất khi UserControl bị hủy và tạo lại
        private static ObservableCollection<TaskDemo> taskList = new ObservableCollection<TaskDemo>();

        public TasksView()
        {
            InitializeComponent();

            taskView = CollectionViewSource.GetDefaultView(taskList);
            taskView.Filter = FilterTasks;

            dgTasks.ItemsSource = taskView;

            CapNhatDanhSachMon();
        }
        private ICollectionView taskView;
        private bool FilterTasks(object obj)
        {
            TaskDemo task = obj as TaskDemo;

            if (task == null)
                return false;

            // Lấy môn học đang chọn
            string mon = cbFilterSubject.SelectedItem?.ToString();

            // Lấy trạng thái đang chọn
            string trangThai = (cbFilterStatus.SelectedItem as ComboBoxItem)
                               ?.Content.ToString();

            // Kiểm tra môn học
            bool dungMon = string.IsNullOrEmpty(mon)
                           || mon == "Tất cả môn"
                           || task.Subject == mon;

            // Kiểm tra trạng thái
            bool dungTrangThai = string.IsNullOrEmpty(trangThai)
                                 || trangThai == "Mọi trạng thái"
                                 || task.Status == trangThai;

            return dungMon && dungTrangThai;
        }
        private void CapNhatDanhSachMon()
{
    string monDangChon = cbFilterSubject.SelectedItem?.ToString();

    cbFilterSubject.Items.Clear();
    cbFilterSubject.Items.Add("Tất cả môn");

    var danhSachMon = taskList
        .Where(t => !string.IsNullOrWhiteSpace(t.Subject))
        .Select(t => t.Subject.Trim())
        .Distinct()
        .OrderBy(m => m);

    foreach (string mon in danhSachMon)
    {
        cbFilterSubject.Items.Add(mon);
    }

    if (!string.IsNullOrEmpty(monDangChon) &&
        cbFilterSubject.Items.Contains(monDangChon))
    {
        cbFilterSubject.SelectedItem = monDangChon;
    }
    else
    {
        cbFilterSubject.SelectedIndex = 0;
    }

    taskView.Refresh();
}
        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            string ten = txtTitle.Text.Trim();
            string mon = txtSubject.Text.Trim();
            string mucDo = (cbPriority.SelectedItem as ComboBoxItem)?.Content.ToString();
            string trangThai = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            DateTime? deadline = Deadline.SelectedDate;

            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên nhiệm vụ!");
                return;
            }

            if (deadline == null)
            {
                MessageBox.Show("Vui lòng chọn deadline!");
                return;
            }

            Brush mau = Brushes.SeaGreen;

            if (mucDo == "Cao")
                mau = Brushes.IndianRed;
            else if (mucDo == "Trung bình")
                mau = Brushes.Orange;
            else
                mau = Brushes.SeaGreen;

            TaskDemo task = new TaskDemo
            {
                Title = ten,
                Subject = mon,
                Deadline = deadline.Value,
                Priority = mucDo,
                PriorityBrush = mau,
                Status = trangThai
            };

            taskList.Add(task);
            CapNhatDanhSachMon();
            MessageBox.Show("Thêm nhiệm vụ thành công!");

            txtTitle.Clear();
            Deadline.SelectedDate = DateTime.Today;

        }

        private void dgTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TaskDemo task = dgTasks.SelectedItem as TaskDemo;

            if (task == null)
                return;

            txtTitle.Text = task.Title;
            Deadline.SelectedDate = task.Deadline;
            txtSubject.Text = task.Subject;

            cbPriority.SelectedIndex =
                task.Priority == "Thấp" ? 0 :
                task.Priority == "Trung bình" ? 1 : 2;

            cbStatus.SelectedIndex =
                task.Status == "Chưa làm" ? 0 :
                task.Status == "Đang làm" ? 1 : 2;
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            TaskDemo task = dgTasks.SelectedItem as TaskDemo;

            if (task == null)
            {
                MessageBox.Show("Vui lòng chọn nhiệm vụ cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhiệm vụ!");
                return;
            }

            if (Deadline.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng chọn deadline!");
                return;
            }

            task.Title = txtTitle.Text.Trim();
            task.Subject = txtSubject.Text.Trim();
            task.Deadline = Deadline.SelectedDate.Value;
            task.Priority = (cbPriority.SelectedItem as ComboBoxItem)?.Content.ToString();
            task.Status = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (task.Priority == "Cao")
                task.PriorityBrush = Brushes.IndianRed;
            else if (task.Priority == "Trung bình")
                task.PriorityBrush = Brushes.Orange;
            else
                task.PriorityBrush = Brushes.SeaGreen;

            CapNhatDanhSachMon();
            MessageBox.Show("Cập nhật nhiệm vụ thành công!");
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            TaskDemo task = dgTasks.SelectedItem as TaskDemo;

            if (task == null)
            {
                MessageBox.Show("Vui lòng chọn nhiệm vụ cần xóa!");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhiệm vụ này?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                taskList.Remove(task);
                CapNhatDanhSachMon();
                dgTasks.SelectedItem = null;

                txtTitle.Clear();
                txtSubject.Clear();
                Deadline.SelectedDate = DateTime.Today;
                cbPriority.SelectedIndex = 1;
                cbStatus.SelectedIndex = 0;

                MessageBox.Show("Xóa nhiệm vụ thành công!");
            }
        }

        private void cbFilterSubject_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (taskView != null)
                taskView.Refresh();
        }
        private void cbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (taskView != null)
                taskView.Refresh();
        }
    }
}