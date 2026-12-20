namespace QuanLySinhVien.UI;

partial class StudentForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel mainLayout = null!;
    private TableLayoutPanel leftPanel = null!;
    private TableLayoutPanel rightPanel = null!;
    private Label titleLabel = null!;
    private Label infoTitleLabel = null!;
    private FlowLayoutPanel searchPanel = null!;
    private Label searchLabel = null!;
    private TextBox _tuKhoaTextBox = null!;
    private Button searchButton = null!;
    private Button reloadButton = null!;
    private TableLayoutPanel inputPanel = null!;
    private Label maSVLabel = null!;
    private TextBox _maSVTextBox = null!;
    private Label hoTenLabel = null!;
    private TextBox _hoTenTextBox = null!;
    private Label ngaySinhLabel = null!;
    private DateTimePicker _ngaySinhPicker = null!;
    private Label gioiTinhLabel = null!;
    private ComboBox _gioiTinhComboBox = null!;
    private Label diemTBLabel = null!;
    private TextBox _diemTBTextBox = null!;
    private FlowLayoutPanel actionPanel = null!;
    private Button addUpdateButton = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;
    private Button clearButton = null!;
    private DataGridView _sinhVienGrid = null!;
    private DataGridViewTextBoxColumn maSVColumn = null!;
    private DataGridViewTextBoxColumn hoTenColumn = null!;
    private DataGridViewTextBoxColumn ngaySinhColumn = null!;
    private DataGridViewTextBoxColumn gioiTinhColumn = null!;
    private DataGridViewTextBoxColumn diemTBColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        mainLayout = new TableLayoutPanel();
        leftPanel = new TableLayoutPanel();
        rightPanel = new TableLayoutPanel();
        titleLabel = new Label();
        infoTitleLabel = new Label();
        searchPanel = new FlowLayoutPanel();
        searchLabel = new Label();
        _tuKhoaTextBox = new TextBox();
        searchButton = new Button();
        reloadButton = new Button();
        inputPanel = new TableLayoutPanel();
        maSVLabel = new Label();
        _maSVTextBox = new TextBox();
        hoTenLabel = new Label();
        _hoTenTextBox = new TextBox();
        ngaySinhLabel = new Label();
        _ngaySinhPicker = new DateTimePicker();
        gioiTinhLabel = new Label();
        _gioiTinhComboBox = new ComboBox();
        diemTBLabel = new Label();
        _diemTBTextBox = new TextBox();
        actionPanel = new FlowLayoutPanel();
        addUpdateButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        clearButton = new Button();
        _sinhVienGrid = new DataGridView();
        mainLayout.SuspendLayout();
        leftPanel.SuspendLayout();
        rightPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        inputPanel.SuspendLayout();
        actionPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_sinhVienGrid).BeginInit();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.SetColumnSpan(titleLabel, 2);
        mainLayout.Controls.Add(leftPanel, 0, 1);
        mainLayout.Controls.Add(rightPanel, 1, 1);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Margin = new Padding(3, 4, 3, 4);
        mainLayout.Name = "mainLayout";
        mainLayout.Padding = new Padding(12);
        mainLayout.RowCount = 2;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1100, 700);
        mainLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.BackColor = Color.FromArgb(226, 238, 251);
        titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(25, 82, 145);
        titleLabel.Location = new Point(21, 21);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(1179, 64);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "QUẢN LÝ SINH VIÊN";
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // leftPanel
        // 
        leftPanel.ColumnCount = 1;
        leftPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        leftPanel.Controls.Add(infoTitleLabel, 0, 0);
        leftPanel.Controls.Add(inputPanel, 0, 1);
        leftPanel.Controls.Add(actionPanel, 0, 2);
        leftPanel.Dock = DockStyle.Fill;
        leftPanel.RowCount = 3;
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        leftPanel.BackColor = Color.FromArgb(245, 247, 250);
        leftPanel.Name = "leftPanel";
        infoTitleLabel.Dock = DockStyle.Fill;
        infoTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        infoTitleLabel.Text = "THÔNG TIN SINH VIÊN";
        infoTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        infoTitleLabel.Padding = new Padding(12, 0, 0, 0);
        infoTitleLabel.Name = "infoTitleLabel";
        //
        // rightPanel
        //
        rightPanel.ColumnCount = 1;
        rightPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightPanel.Controls.Add(searchPanel, 0, 0);
        rightPanel.Controls.Add(_sinhVienGrid, 0, 1);
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.RowCount = 2;
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rightPanel.Name = "rightPanel";
        //
        // searchPanel
        // 
        searchPanel.Controls.Add(searchLabel);
        searchPanel.Controls.Add(_tuKhoaTextBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(reloadButton);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(21, 89);
        searchPanel.Margin = new Padding(3, 4, 3, 4);
        searchPanel.Name = "searchPanel";
        searchPanel.Padding = new Padding(0, 11, 0, 0);
        searchPanel.Size = new Size(1179, 56);
        searchPanel.TabIndex = 1;
        searchPanel.WrapContents = false;
        // 
        // searchLabel
        // 
        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(0, 20);
        searchLabel.Margin = new Padding(0, 9, 9, 0);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(144, 20);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Tìm sinh viên:";
        // 
        // _tuKhoaTextBox
        // 
        _tuKhoaTextBox.Location = new Point(153, 14);
        _tuKhoaTextBox.Margin = new Padding(0, 3, 9, 0);
        _tuKhoaTextBox.Name = "_tuKhoaTextBox";
        _tuKhoaTextBox.Size = new Size(319, 27);
        _tuKhoaTextBox.TabIndex = 1;
        // 
        // searchButton
        // 
        searchButton.AutoSize = true;
        searchButton.Location = new Point(481, 11);
        searchButton.Margin = new Padding(0, 0, 9, 0);
        searchButton.MinimumSize = new Size(103, 43);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(103, 43);
        searchButton.TabIndex = 2;
        searchButton.Text = "Tìm";
        searchButton.UseVisualStyleBackColor = true;
        // 
        // reloadButton
        // 
        reloadButton.AutoSize = true;
        reloadButton.Location = new Point(593, 11);
        reloadButton.Margin = new Padding(0, 0, 9, 0);
        reloadButton.MinimumSize = new Size(103, 43);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(103, 43);
        reloadButton.TabIndex = 3;
        reloadButton.Text = "Tải lại";
        reloadButton.UseVisualStyleBackColor = true;
        // 
        // inputPanel
        // 
        inputPanel.ColumnCount = 1;
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        inputPanel.Controls.Add(maSVLabel, 0, 0);
        inputPanel.Controls.Add(_maSVTextBox, 0, 1);
        inputPanel.Controls.Add(hoTenLabel, 0, 2);
        inputPanel.Controls.Add(_hoTenTextBox, 0, 3);
        inputPanel.Controls.Add(ngaySinhLabel, 0, 4);
        inputPanel.Controls.Add(_ngaySinhPicker, 0, 5);
        inputPanel.Controls.Add(gioiTinhLabel, 0, 6);
        inputPanel.Controls.Add(_gioiTinhComboBox, 0, 7);
        inputPanel.Controls.Add(diemTBLabel, 0, 8);
        inputPanel.Controls.Add(_diemTBTextBox, 0, 9);
        inputPanel.Dock = DockStyle.Fill;
        inputPanel.Margin = new Padding(0);
        inputPanel.Name = "inputPanel";
        inputPanel.Padding = new Padding(12, 12, 12, 6);
        inputPanel.RowCount = 10;
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        // 
        // maSVLabel
        // 
        maSVLabel.Dock = DockStyle.Fill;
        maSVLabel.Location = new Point(3, 5);
        maSVLabel.Name = "maSVLabel";
        maSVLabel.Size = new Size(288, 32);
        maSVLabel.TabIndex = 0;
        maSVLabel.Text = "Mã sinh viên";
        maSVLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _maSVTextBox
        // 
        _maSVTextBox.Dock = DockStyle.Fill;
        _maSVTextBox.Location = new Point(3, 41);
        _maSVTextBox.Margin = new Padding(3, 4, 3, 4);
        _maSVTextBox.Name = "_maSVTextBox";
        _maSVTextBox.Size = new Size(288, 27);
        _maSVTextBox.TabIndex = 1;
        // 
        // hoTenLabel
        // 
        hoTenLabel.Dock = DockStyle.Fill;
        hoTenLabel.Location = new Point(297, 5);
        hoTenLabel.Name = "hoTenLabel";
        hoTenLabel.Size = new Size(288, 32);
        hoTenLabel.TabIndex = 2;
        hoTenLabel.Text = "Họ tên";
        hoTenLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _hoTenTextBox
        // 
        _hoTenTextBox.Dock = DockStyle.Fill;
        _hoTenTextBox.Location = new Point(297, 41);
        _hoTenTextBox.Margin = new Padding(3, 4, 3, 4);
        _hoTenTextBox.Name = "_hoTenTextBox";
        _hoTenTextBox.Size = new Size(288, 27);
        _hoTenTextBox.TabIndex = 3;
        // 
        // ngaySinhLabel
        // 
        ngaySinhLabel.Dock = DockStyle.Fill;
        ngaySinhLabel.Location = new Point(591, 5);
        ngaySinhLabel.Name = "ngaySinhLabel";
        ngaySinhLabel.Size = new Size(288, 32);
        ngaySinhLabel.TabIndex = 4;
        ngaySinhLabel.Text = "Ngày sinh";
        ngaySinhLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _ngaySinhPicker
        // 
        _ngaySinhPicker.Dock = DockStyle.Fill;
        _ngaySinhPicker.Format = DateTimePickerFormat.Short;
        _ngaySinhPicker.Location = new Point(591, 41);
        _ngaySinhPicker.Margin = new Padding(3, 4, 3, 4);
        _ngaySinhPicker.Name = "_ngaySinhPicker";
        _ngaySinhPicker.Size = new Size(288, 27);
        _ngaySinhPicker.TabIndex = 5;
        // 
        // gioiTinhLabel
        // 
        gioiTinhLabel.Dock = DockStyle.Fill;
        gioiTinhLabel.Location = new Point(885, 5);
        gioiTinhLabel.Name = "gioiTinhLabel";
        gioiTinhLabel.Size = new Size(291, 32);
        gioiTinhLabel.TabIndex = 6;
        gioiTinhLabel.Text = "Giới tính";
        gioiTinhLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _gioiTinhComboBox
        // 
        _gioiTinhComboBox.Dock = DockStyle.Fill;
        _gioiTinhComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _gioiTinhComboBox.Items.AddRange(new object[] { "Nam", "Nữ" });
        _gioiTinhComboBox.Location = new Point(885, 41);
        _gioiTinhComboBox.Margin = new Padding(3, 4, 3, 4);
        _gioiTinhComboBox.Name = "_gioiTinhComboBox";
        _gioiTinhComboBox.Size = new Size(291, 28);
        _gioiTinhComboBox.TabIndex = 7;
        // 
        // diemTBLabel
        // 
        diemTBLabel.Dock = DockStyle.Fill;
        diemTBLabel.Location = new Point(3, 73);
        diemTBLabel.Name = "diemTBLabel";
        diemTBLabel.Size = new Size(288, 32);
        diemTBLabel.TabIndex = 8;
        diemTBLabel.Text = "Điểm trung bình";
        diemTBLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _diemTBTextBox
        // 
        _diemTBTextBox.Dock = DockStyle.Fill;
        _diemTBTextBox.Location = new Point(3, 109);
        _diemTBTextBox.Margin = new Padding(3, 4, 3, 4);
        _diemTBTextBox.Name = "_diemTBTextBox";
        _diemTBTextBox.Size = new Size(288, 27);
        _diemTBTextBox.TabIndex = 9;
        // 
        // actionPanel
        // 
        actionPanel.Controls.Add(addUpdateButton);
        actionPanel.Controls.Add(editButton);
        actionPanel.Controls.Add(deleteButton);
        actionPanel.Controls.Add(clearButton);
        actionPanel.Dock = DockStyle.Fill;
        actionPanel.FlowDirection = FlowDirection.LeftToRight;
        actionPanel.Margin = new Padding(0);
        actionPanel.Name = "actionPanel";
        actionPanel.Padding = new Padding(12, 8, 12, 8);
        actionPanel.WrapContents = true;
        // 
        // addUpdateButton
        // 
        addUpdateButton.FlatStyle = FlatStyle.Flat;
        addUpdateButton.BackColor = Color.FromArgb(25, 145, 91);
        addUpdateButton.ForeColor = Color.White;
        addUpdateButton.Location = new Point(12, 8);
        addUpdateButton.Margin = new Padding(0, 0, 8, 8);
        addUpdateButton.Size = new Size(125, 38);
        addUpdateButton.Name = "addUpdateButton";
        addUpdateButton.TabIndex = 0;
        addUpdateButton.Text = "Thêm";
        addUpdateButton.UseVisualStyleBackColor = false;
        //
        // editButton
        //
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.BackColor = Color.FromArgb(31, 119, 220);
        editButton.ForeColor = Color.White;
        editButton.Location = new Point(145, 8);
        editButton.Margin = new Padding(0, 0, 8, 8);
        editButton.Size = new Size(125, 38);
        editButton.Name = "editButton";
        editButton.TabIndex = 1;
        editButton.Text = "Sửa";
        editButton.UseVisualStyleBackColor = false;
        //
        // deleteButton
        // 
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.BackColor = Color.FromArgb(220, 65, 75);
        deleteButton.ForeColor = Color.White;
        deleteButton.Location = new Point(145, 8);
        deleteButton.Margin = new Padding(0, 0, 8, 8);
        deleteButton.Size = new Size(125, 38);
        deleteButton.Name = "deleteButton";
        deleteButton.TabIndex = 2;
        deleteButton.Text = "Xóa";
        deleteButton.UseVisualStyleBackColor = false;
        // 
        // clearButton
        // 
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.BackColor = Color.FromArgb(105, 115, 125);
        clearButton.ForeColor = Color.White;
        clearButton.Location = new Point(12, 54);
        clearButton.Margin = new Padding(0, 0, 8, 8);
        clearButton.Size = new Size(125, 38);
        clearButton.Name = "clearButton";
        clearButton.TabIndex = 3;
        clearButton.Text = "Làm mới";
        clearButton.UseVisualStyleBackColor = false;
        // 
        // _sinhVienGrid
        // 
        _sinhVienGrid.AllowUserToAddRows = false;
        _sinhVienGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _sinhVienGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _sinhVienGrid.ColumnHeadersHeight = 29;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _sinhVienGrid.DefaultCellStyle = dataGridViewCellStyle2;
        _sinhVienGrid.Dock = DockStyle.Fill;
        _sinhVienGrid.BackgroundColor = Color.White;
        _sinhVienGrid.BorderStyle = BorderStyle.FixedSingle;
        _sinhVienGrid.Location = new Point(21, 372);
        _sinhVienGrid.Margin = new Padding(3, 4, 3, 4);
        _sinhVienGrid.MultiSelect = false;
        _sinhVienGrid.Name = "_sinhVienGrid";
        _sinhVienGrid.ReadOnly = true;
        _sinhVienGrid.RowHeadersVisible = false;
        _sinhVienGrid.RowHeadersWidth = 51;
        _sinhVienGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _sinhVienGrid.Size = new Size(1179, 510);
        _sinhVienGrid.TabIndex = 4;
        // 
        // StudentForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(950, 620);
        Name = "StudentForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý sinh viên";
        mainLayout.ResumeLayout(false);
        leftPanel.ResumeLayout(false);
        rightPanel.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        inputPanel.ResumeLayout(false);
        inputPanel.PerformLayout();
        actionPanel.ResumeLayout(false);
        actionPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_sinhVienGrid).EndInit();
        ResumeLayout(false);
    }
}
