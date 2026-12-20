using System.ComponentModel;
using System.Globalization;
using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.UI;

public partial class StudentForm : Form
{
    private readonly SinhVienBLL _sinhVienBLL = new(new SinhVienDAL());
    private string? _maSVDangChon;

    public StudentForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        _ngaySinhPicker.MaxDate = DateTime.Today;
        searchButton.Click += async (_, _) => await RunSafelyAsync(TaiDanhSachAsync);
        reloadButton.Click += async (_, _) => await RunSafelyAsync(async () =>
        {
            _tuKhoaTextBox.Clear();
            await TaiDanhSachAsync();
        });
        addUpdateButton.Click += async (_, _) => await RunSafelyAsync(ThemAsync);
        editButton.Click += async (_, _) => await RunSafelyAsync(CapNhatAsync);
        deleteButton.Click += async (_, _) => await XoaAsync();
        clearButton.Click += (_, _) => LamMoiForm();
        _tuKhoaTextBox.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await RunSafelyAsync(TaiDanhSachAsync);
            }
        };
        _sinhVienGrid.SelectionChanged += (_, _) => HienThiSinhVienDangChon();
        Load += async (_, _) => await RunSafelyAsync(async () =>
        {
            await _sinhVienBLL.InitializeDatabaseAsync();
            await TaiDanhSachAsync();
        });
    }

    private async Task ThemAsync()
    {
        await _sinhVienBLL.ThemAsync(TaoSinhVienTuForm());
        MessageBox.Show("Thêm sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        await TaiDanhSachAsync();
        LamMoiForm();
    }

    private async Task CapNhatAsync()
    {
        if (_maSVDangChon is null)
        {
            MessageBox.Show("Hãy chọn sinh viên cần sửa.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await _sinhVienBLL.CapNhatAsync(TaoSinhVienTuForm());
        MessageBox.Show("Cập nhật sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        await TaiDanhSachAsync();
        LamMoiForm();
    }

    private SinhVien TaoSinhVienTuForm()
    {
        if (!decimal.TryParse(_diemTBTextBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var diemTB))
        {
            throw new ArgumentException("Điểm trung bình phải là một số hợp lệ.");
        }

        return new SinhVien
        {
            MaSV = _maSVTextBox.Text,
            HoTen = _hoTenTextBox.Text,
            NgaySinh = _ngaySinhPicker.Value.Date,
            GioiTinh = _gioiTinhComboBox.SelectedItem as string ?? string.Empty,
            DiemTB = diemTB
        };
    }

    private async Task XoaAsync()
    {
        if (_maSVDangChon is null)
        {
            MessageBox.Show("Hãy chọn sinh viên cần xóa.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Bạn có chắc muốn xóa sinh viên {_maSVDangChon}?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        await RunSafelyAsync(async () =>
        {
            await _sinhVienBLL.XoaAsync(_maSVDangChon);
            await TaiDanhSachAsync();
            LamMoiForm();
        });
    }

    private async Task TaiDanhSachAsync()
    {
        var danhSach = await _sinhVienBLL.LayDanhSachAsync(_tuKhoaTextBox.Text);
        _sinhVienGrid.DataSource = danhSach;
        _sinhVienGrid.ClearSelection();
    }

    private void HienThiSinhVienDangChon()
    {
        var currentRow = _sinhVienGrid.CurrentRow;
        if (currentRow is null || !currentRow.Selected || currentRow.DataBoundItem is not SinhVien sinhVien)
        {
            return;
        }

        _maSVDangChon = sinhVien.MaSV;
        _maSVTextBox.Text = sinhVien.MaSV;
        _maSVTextBox.ReadOnly = true;
        _hoTenTextBox.Text = sinhVien.HoTen;
        _ngaySinhPicker.Value = sinhVien.NgaySinh;
        _gioiTinhComboBox.SelectedItem = sinhVien.GioiTinh;
        _diemTBTextBox.Text = sinhVien.DiemTB.ToString(CultureInfo.CurrentCulture);
    }

    private void LamMoiForm()
    {
        _maSVDangChon = null;
        _maSVTextBox.ReadOnly = false;
        _maSVTextBox.Clear();
        _hoTenTextBox.Clear();
        _ngaySinhPicker.Value = DateTime.Today;
        _gioiTinhComboBox.SelectedIndex = -1;
        _diemTBTextBox.Clear();
        _sinhVienGrid.ClearSelection();
        _maSVTextBox.Focus();
    }

    private async Task RunSafelyAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Không thể hoàn tất thao tác", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    }
