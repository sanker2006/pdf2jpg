using System.Diagnostics;

namespace PdfToJpgTool;

internal sealed class MainForm : Form
{
    private readonly ListBox _fileList = new();
    private readonly TextBox _outputBox = new();
    private readonly NumericUpDown _dpiInput = new();
    private readonly NumericUpDown _qualityInput = new();
    private readonly TextBox _pageRangeBox = new();
    private readonly ComboBox _pageNumberDigitsBox = new();
    private readonly CheckBox _overwriteCheck = new();
    private readonly ProgressBar _progressBar = new();
    private readonly TextBox _logBox = new();
    private readonly Button _startButton = new();
    private readonly Button _cancelButton = new();
    private CancellationTokenSource? _cancellationTokenSource;

    public MainForm()
    {
        Text = "PDF 转 JPG 工具";
        Width = 960;
        Height = 700;
        MinimumSize = new Size(880, 620);
        StartPosition = FormStartPosition.CenterScreen;

        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(12)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 66));

        root.Controls.Add(BuildFilePanel(), 0, 0);
        root.Controls.Add(BuildOutputPanel(), 0, 1);
        root.Controls.Add(BuildOptionsPanel(), 0, 2);
        root.Controls.Add(BuildActionPanel(), 0, 3);
        root.Controls.Add(BuildLogPanel(), 0, 4);

        Controls.Add(root);
    }

    private Control BuildFilePanel()
    {
        var panel = new GroupBox { Text = "PDF 文件", Dock = DockStyle.Fill };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));

        _fileList.Dock = DockStyle.Fill;
        _fileList.HorizontalScrollbar = true;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
        buttons.Controls.Add(MakeButton("添加 PDF", AddPdfFiles));
        buttons.Controls.Add(MakeButton("移除选中", RemoveSelectedFiles));
        buttons.Controls.Add(MakeButton("清空列表", ClearFiles));

        layout.Controls.Add(_fileList, 0, 0);
        layout.Controls.Add(buttons, 1, 0);
        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildOutputPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));

        panel.Controls.Add(new Label { Text = "输出目录", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
        _outputBox.Dock = DockStyle.Fill;
        _outputBox.PlaceholderText = "不填写时默认输出到 PDF 同级 _jpg_output 文件夹";
        panel.Controls.Add(_outputBox, 1, 0);
        panel.Controls.Add(MakeButton("选择目录", SelectOutputDirectory), 2, 0);
        return panel;
    }

    private Control BuildOptionsPanel()
    {
        var panel = new GroupBox { Text = "转换参数", Dock = DockStyle.Fill };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 2, Padding = new Padding(8) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        _dpiInput.Minimum = 72;
        _dpiInput.Maximum = 1200;
        _dpiInput.Value = 200;
        _dpiInput.Increment = 50;
        _dpiInput.Dock = DockStyle.Fill;

        _qualityInput.Minimum = 1;
        _qualityInput.Maximum = 100;
        _qualityInput.Value = 90;
        _qualityInput.Dock = DockStyle.Fill;

        _pageNumberDigitsBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _pageNumberDigitsBox.Items.AddRange(new object[] { "4 位：0001", "3 位：001" });
        _pageNumberDigitsBox.SelectedIndex = 0;
        _pageNumberDigitsBox.Dock = DockStyle.Fill;

        _pageRangeBox.Dock = DockStyle.Fill;
        _pageRangeBox.PlaceholderText = "例如 1-5,8,10-12；留空表示全部";

        _overwriteCheck.Text = "覆盖已存在文件";
        _overwriteCheck.Dock = DockStyle.Fill;

        layout.Controls.Add(new Label { Text = "DPI", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
        layout.Controls.Add(_dpiInput, 1, 0);
        layout.Controls.Add(new Label { Text = "JPG质量", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 0);
        layout.Controls.Add(_qualityInput, 3, 0);
        layout.Controls.Add(new Label { Text = "编号位数", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 4, 0);
        layout.Controls.Add(_pageNumberDigitsBox, 5, 0);
        layout.Controls.Add(new Label { Text = "页面范围", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
        layout.Controls.Add(_pageRangeBox, 1, 1);
        layout.SetColumnSpan(_pageRangeBox, 3);
        layout.Controls.Add(_overwriteCheck, 4, 1);
        layout.SetColumnSpan(_overwriteCheck, 2);

        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildActionPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));

        _progressBar.Dock = DockStyle.Fill;
        _progressBar.Style = ProgressBarStyle.Continuous;

        _startButton.Text = "开始转换";
        _startButton.Dock = DockStyle.Fill;
        _startButton.Click += async (_, _) => await StartConversionAsync();

        _cancelButton.Text = "取消";
        _cancelButton.Dock = DockStyle.Fill;
        _cancelButton.Enabled = false;
        _cancelButton.Click += (_, _) => _cancellationTokenSource?.Cancel();

        var openButton = MakeButton("打开输出目录", OpenOutputDirectory);

        panel.Controls.Add(_progressBar, 0, 0);
        panel.Controls.Add(_startButton, 1, 0);
        panel.Controls.Add(_cancelButton, 2, 0);
        panel.Controls.Add(openButton, 3, 0);
        return panel;
    }

    private Control BuildLogPanel()
    {
        var panel = new GroupBox { Text = "日志", Dock = DockStyle.Fill };
        _logBox.Dock = DockStyle.Fill;
        _logBox.Multiline = true;
        _logBox.ScrollBars = ScrollBars.Vertical;
        _logBox.ReadOnly = true;
        panel.Controls.Add(_logBox);
        return panel;
    }

    private static Button MakeButton(string text, Action action)
    {
        var button = new Button { Text = text, Width = 100, Height = 32, Margin = new Padding(4) };
        button.Click += (_, _) => action();
        return button;
    }

    private void AddPdfFiles()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "PDF 文件 (*.pdf)|*.pdf",
            Multiselect = true,
            Title = "选择 PDF 文件"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (var fileName in dialog.FileNames)
        {
            if (!_fileList.Items.Contains(fileName))
            {
                _fileList.Items.Add(fileName);
            }
        }
    }

    private void RemoveSelectedFiles()
    {
        while (_fileList.SelectedItems.Count > 0)
        {
            var selected = _fileList.SelectedItems[0];
            if (selected is not null)
            {
                _fileList.Items.Remove(selected);
            }
        }
    }

    private void ClearFiles()
    {
        _fileList.Items.Clear();
    }

    private void SelectOutputDirectory()
    {
        using var dialog = new FolderBrowserDialog { Description = "选择 JPG 输出目录" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _outputBox.Text = dialog.SelectedPath;
        }
    }

    private async Task StartConversionAsync()
    {
        if (_fileList.Items.Count == 0)
        {
            MessageBox.Show(this, "请先添加 PDF 文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SetRunningState(true);
        _logBox.Clear();
        _progressBar.Value = 0;
        _cancellationTokenSource = new CancellationTokenSource();

        var options = new PdfConversionOptions(
            _fileList.Items.Cast<string>().ToArray(),
            string.IsNullOrWhiteSpace(_outputBox.Text) ? null : _outputBox.Text.Trim(),
            (int)_dpiInput.Value,
            (long)_qualityInput.Value,
            _pageRangeBox.Text.Trim(),
            _overwriteCheck.Checked,
            GetSelectedPageNumberDigits());

        try
        {
            var converter = new PdfToJpgConverter();
            await converter.ConvertAsync(
                options,
                new Progress<string>(AppendLog),
                new Progress<int>(value => _progressBar.Value = Math.Clamp(value, 0, 100)),
                _cancellationTokenSource.Token);

            AppendLog("全部任务处理完成。");
        }
        catch (OperationCanceledException)
        {
            AppendLog("用户已取消转换。");
        }
        catch (Exception ex)
        {
            AppendLog($"转换失败：{ex.Message}");
            MessageBox.Show(this, ex.Message, "转换失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
        }
    }

    private int GetSelectedPageNumberDigits()
    {
        return _pageNumberDigitsBox.SelectedIndex == 1 ? 3 : 4;
    }

    private void OpenOutputDirectory()
    {
        var target = _outputBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(target) && _fileList.Items.Count > 0)
        {
            var firstPdf = _fileList.Items[0]?.ToString();
            if (!string.IsNullOrWhiteSpace(firstPdf))
            {
                target = Path.Combine(Path.GetDirectoryName(firstPdf) ?? Environment.CurrentDirectory, "_jpg_output");
            }
        }

        if (string.IsNullOrWhiteSpace(target) || !Directory.Exists(target))
        {
            MessageBox.Show(this, "输出目录还不存在。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = target,
            UseShellExecute = true
        });
    }

    private void AppendLog(string message)
    {
        _logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private void SetRunningState(bool running)
    {
        _startButton.Enabled = !running;
        _cancelButton.Enabled = running;
    }
}
