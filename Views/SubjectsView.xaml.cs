using DoAn.Data;
using DoAn.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DoAn.Views
{
    public class ColorOption
    {
        public string Name { get; set; } = "";
        public Brush Brush { get; set; } = Brushes.RoyalBlue;
    }

    public partial class SubjectsView : UserControl
    {
        private readonly List<ColorOption> _colorOptions = new()
        {
            new ColorOption { Name = "Xanh dương", Brush = Brushes.RoyalBlue },
            new ColorOption { Name = "Cam",        Brush = Brushes.Orange },
            new ColorOption { Name = "Xanh lá",    Brush = Brushes.SeaGreen },
            new ColorOption { Name = "Đỏ",         Brush = Brushes.IndianRed },
            new ColorOption { Name = "Tím",        Brush = Brushes.MediumPurple },
        };

        public SubjectsView()
        {
            InitializeComponent();
            cbColor.ItemsSource = _colorOptions;
            cbColor.SelectedIndex = 0;

            LoadSubjects();
        }

        private void LoadSubjects(string keyword = "")
        {
            try
            {
                using var context = new AppDbContext();
                var query = context.MonHocs.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string key = keyword.Trim().ToLower();
                    query = query.Where(m => m.TenMon.ToLower().Contains(key)
                                          || m.MaMon.ToLower().Contains(key));
                }

                dgSubjects.ItemsSource = query.OrderBy(m => m.MaMon).ToList();
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Không thể tải danh sách môn học từ CSDL.\nChi tiết: {detail}",
                                "Lỗi kết nối dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            txtCode.Clear();
            txtName.Clear();
            txtCredits.Clear();
            txtLecturer.Clear();
            cbColor.SelectedIndex = 0;
            dgSubjects.SelectedItem = null;
        }

        private bool ValidateInput(out int credits)
        {
            credits = 0;

            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã môn và Tên môn!", "Thiếu thông tin",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtCredits.Text.Trim(), out credits) || credits <= 0)
            {
                MessageBox.Show("Số tín chỉ phải là số nguyên lớn hơn 0!", "Dữ liệu không hợp lệ",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadSubjects(txtSearch.Text);
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput(out int credits)) return;

            string code = txtCode.Text.Trim().ToUpper();
            var selectedColor = cbColor.SelectedItem as ColorOption ?? _colorOptions[0];

            using var context = new AppDbContext();

            if (context.MonHocs.Any(m => m.MaMon.ToUpper() == code))
            {
                MessageBox.Show($"Mã môn '{code}' đã tồn tại!", "Trùng mã môn",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var monMoi = new MonHoc
            {
                MaMon = code,
                TenMon = txtName.Text.Trim(),
                SoTinChi = credits,
                GiangVien = txtLecturer.Text.Trim(),
                MauDaiDien = selectedColor.Brush.ToString()
            };

            context.MonHocs.Add(monMoi);
            context.SaveChanges();

            LoadSubjects(txtSearch.Text);
            ClearForm();
            MessageBox.Show("Thêm môn học thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dgSubjects.SelectedItem is not MonHoc selected)
            {
                MessageBox.Show("Vui lòng chọn một môn học trong danh sách để sửa!", "Chưa chọn môn",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateInput(out int credits)) return;

            string newCode = txtCode.Text.Trim().ToUpper();
            var selectedColor = cbColor.SelectedItem as ColorOption ?? _colorOptions[0];

            using var context = new AppDbContext();

            if (context.MonHocs.Any(m => m.MaMon.ToUpper() == newCode && m.Id != selected.Id))
            {
                MessageBox.Show($"Mã môn '{newCode}' đã thuộc về một môn học khác!", "Trùng mã môn",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var monCanSua = context.MonHocs.Find(selected.Id);
            if (monCanSua == null) return;

            monCanSua.MaMon = newCode;
            monCanSua.TenMon = txtName.Text.Trim();
            monCanSua.SoTinChi = credits;
            monCanSua.GiangVien = txtLecturer.Text.Trim();
            monCanSua.MauDaiDien = selectedColor.Brush.ToString();

            context.SaveChanges();

            LoadSubjects(txtSearch.Text);
            ClearForm();
            MessageBox.Show("Cập nhật môn học thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSubjects.SelectedItem is not MonHoc selected)
            {
                MessageBox.Show("Vui lòng chọn một môn học trong danh sách để xóa!", "Chưa chọn môn",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa môn '{selected.TenMon}' ({selected.MaMon}) không?",
                                          "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            using var context = new AppDbContext();
            var monCanXoa = context.MonHocs
                                   .Include(m => m.BaiTaps)
                                   .FirstOrDefault(m => m.Id == selected.Id);

            if (monCanXoa == null) return;

            if (monCanXoa.BaiTaps.Any())
            {
                MessageBox.Show($"Không thể xóa vì môn này đang có {monCanXoa.BaiTaps.Count} bài tập liên kết!",
                                "Ràng buộc dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            context.MonHocs.Remove(monCanXoa);
            context.SaveChanges();

            LoadSubjects(txtSearch.Text);
            ClearForm();
            MessageBox.Show("Đã xóa môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DgSubjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSubjects.SelectedItem is not MonHoc selected) return;

            txtCode.Text = selected.MaMon;
            txtName.Text = selected.TenMon;
            txtCredits.Text = selected.SoTinChi.ToString();
            txtLecturer.Text = selected.GiangVien;

            cbColor.SelectedItem = _colorOptions.FirstOrDefault(c => c.Brush.ToString() == selected.MauDaiDien)
                                   ?? _colorOptions[0];
        }
    }
}