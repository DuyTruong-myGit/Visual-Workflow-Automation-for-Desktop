using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlowClick.Core.Interfaces;
using FlowClick.Core.Models;
using FlowClick.Core.Steps;
using FlowClick.UI.Logging;
using FlowClick.UI.Services;
using Microsoft.Win32;

namespace FlowClick.UI.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IWorkflowEngine _engine;
        private readonly IProfileRepository _profileRepo;
        private readonly IObservableLogSink _logSink;
        private readonly ICoordinatePicker _coordinatePicker;
        private CancellationTokenSource? _cts;

        [ObservableProperty]
        private string _bulkCodes = "GIFTCODE2026_01\nGIFTCODE2026_02\nGIFTCODE2026_03";

        [ObservableProperty]
        private string _profileName = "Notepad Auto-Fill Profile";

        [ObservableProperty]
        private string _profileDescription = "Tự động hóa điền Giftcode vào Notepad";

        [ObservableProperty]
        private EngineStatus _status = EngineStatus.Idle;

        [ObservableProperty]
        private WorkflowStep? _selectedStep;

        [ObservableProperty]
        private string _codeStats = "0 mã";

        [ObservableProperty]
        private bool _autoDeduplication = true;

        partial void OnBulkCodesChanged(string value) => UpdateCodeStats();

        private void UpdateCodeStats()
        {
            var allCodes = (BulkCodes ?? string.Empty)
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .Where(c => !string.IsNullOrEmpty(c))
                .ToList();

            int total = allCodes.Count;
            int unique = allCodes.Distinct(StringComparer.OrdinalIgnoreCase).Count();
            int duplicates = total - unique;

            CodeStats = duplicates > 0
                ? $"{total} mã · {duplicates} trùng lặp"
                : $"{total} mã · không có trùng";
        }

        public ObservableCollection<WorkflowStep> Steps { get; } = new();
        public ObservableCollection<LogEntry> Logs { get; } = new();

        public MainViewModel(
            IWorkflowEngine engine, 
            IProfileRepository profileRepo, 
            IObservableLogSink logSink,
            ICoordinatePicker coordinatePicker)
        {
            _engine = engine;
            _profileRepo = profileRepo;
            _logSink = logSink;
            _coordinatePicker = coordinatePicker;

            _engine.StatusChanged += s => Application.Current.Dispatcher.Invoke(() => Status = s);
            _engine.StepExecuting += (code, step) => AddLog($"Đang chạy bước: '{step}' (Code: '{code}')", "INFO");
            _engine.StepCompleted += (code, success, error) => Application.Current.Dispatcher.Invoke(() =>
            {
                if (success)
                    AddLog($"Hoàn thành bước cho code '{code}'", "INFO");
                else
                    AddLog($"Thất bại tại code '{code}': {error}", "ERROR");
            });
            _engine.CodeCompleted += code => AddLog($"Đã xử lý xong code '{code}'", "INFO");
            _engine.WorkflowCompleted += () => AddLog("Quy trình tự động hóa hoàn tất.", "INFO");

            _logSink.LogReceived += entry => Application.Current.Dispatcher.Invoke(() => Logs.Add(entry));

            LoadDefaultWorkflowSteps();
        }

        private void AddLog(string msg, string lvl)
        {
            Application.Current.Dispatcher.Invoke(() => Logs.Add(new LogEntry(DateTime.Now, lvl, msg)));
        }

        private void LoadDefaultWorkflowSteps()
        {
            Steps.Clear();
            Steps.Add(new ClickStep { Name = "1. Click vào Notepad", X = 300, Y = 200, ClickType = MouseClickType.LeftClick, DelayAfterMs = 200 });
            Steps.Add(new KeyPressStep { Name = "2. Chọn tất cả (Ctrl+A)", KeyCombination = "ctrl+a", DelayAfterMs = 100 });
            Steps.Add(new SetClipboardStep { Name = "3. Gán Clipboard = code", TextTemplate = "{code}", DelayAfterMs = 100 });
            Steps.Add(new KeyPressStep { Name = "4. Dán (Ctrl+V)", KeyCombination = "ctrl+v", DelayAfterMs = 200 });
            Steps.Add(new KeyPressStep { Name = "5. Xuống dòng (Enter)", KeyCombination = "enter", DelayAfterMs = 500 });
        }

        [RelayCommand]
        private async Task StartAsync()
        {
            if (Status != EngineStatus.Idle) return;

            var rawCodes = BulkCodes
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .Where(c => !string.IsNullOrEmpty(c))
                .ToList();

            if (rawCodes.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập danh sách mã giftcode.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<string> codes;
            if (AutoDeduplication)
            {
                codes = rawCodes.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                int removed = rawCodes.Count - codes.Count;
                if (removed > 0)
                    AddLog($"Đã loại bỏ {removed} mã trùng lặp. Còn lại: {codes.Count} mã.", "INFO");
            }
            else
            {
                codes = rawCodes;
            }

            AddLog($"Chuẩn bị thực thi {codes.Count} mã giftcode...", "INFO");

            var profile = new Profile
            {
                Name = ProfileName,
                Description = ProfileDescription,
                Steps = Steps.ToList()
            };

            _cts = new CancellationTokenSource();

            Logs.Clear();
            AddLog($"Bắt đầu tự động hóa: {codes.Count} mã, {Steps.Count} bước/mã.", "INFO");

            try
            {
                await Task.Run(() => _engine.RunAsync(profile, codes, _cts.Token));
            }
            catch (Exception ex)
            {
                AddLog($"Lỗi hệ thống: {ex.Message}", "ERROR");
            }
        }

        [RelayCommand]
        private void DeduplicateCodes()
        {
            var unique = BulkCodes
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            BulkCodes = string.Join("\n", unique);
            AddLog($"Đã loại bỏ trùng lặp. Còn lại {unique.Count} mã duy nhất.", "INFO");
        }

        [RelayCommand]
        private async Task ImportCodesFromFileAsync()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Tải danh sách mã Giftcode",
                Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                string[] lines = await File.ReadAllLinesAsync(dialog.FileName);
                var codes = lines
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrEmpty(l))
                    .ToList();

                if (codes.Count == 0)
                {
                    MessageBox.Show("File không chứa mã nào hợp lệ.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Merge or replace
                var existing = BulkCodes
                    .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .ToList();

                if (existing.Count > 0)
                {
                    var result = MessageBox.Show(
                        $"Đã có {existing.Count} mã trong danh sách.\nBấm Yes để THÊM vào danh sách hiện tại.\nBấm No để THAY THẾ toàn bộ.",
                        "Xử lý dữ liệu hiện tại",
                        MessageBoxButton.YesNoCancel,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Cancel) return;

                    if (result == MessageBoxResult.Yes)
                        codes = existing.Concat(codes).ToList();
                }

                BulkCodes = string.Join("\n", codes);
                AddLog($"Đã tải {codes.Count} mã từ file: {Path.GetFileName(dialog.FileName)}", "INFO");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Pause() => _engine.Pause();

        [RelayCommand]
        private void Resume() => _engine.Resume();

        [RelayCommand]
        private void Stop()
        {
            _cts?.Cancel();
            _engine.Resume();
        }

        [RelayCommand]
        private void AddClickStep() => Steps.Add(new ClickStep { Name = "Click chuột mới", X = 0, Y = 0, ClickType = MouseClickType.LeftClick, DelayAfterMs = 100 });

        [RelayCommand]
        private void AddDelayStep() => Steps.Add(new DelayStep { Name = "Chờ mới", DelayMs = 1000, IsRandom = false, DelayAfterMs = 0 });

        [RelayCommand]
        private void AddSetClipboardStep() => Steps.Add(new SetClipboardStep { Name = "Gán Clipboard mới", TextTemplate = "{code}", DelayAfterMs = 100 });

        [RelayCommand]
        private void AddKeyPressStep() => Steps.Add(new KeyPressStep { Name = "Nhấn phím mới", KeyCombination = "enter", DelayAfterMs = 100 });

        [RelayCommand]
        private void RemoveStep()
        {
            if (SelectedStep != null)
            {
                Steps.Remove(SelectedStep);
            }
        }

        [RelayCommand]
        private void MoveStepUp()
        {
            if (SelectedStep == null) return;
            int idx = Steps.IndexOf(SelectedStep);
            if (idx > 0)
            {
                Steps.Move(idx, idx - 1);
            }
        }

        [RelayCommand]
        private void MoveStepDown()
        {
            if (SelectedStep == null) return;
            int idx = Steps.IndexOf(SelectedStep);
            if (idx < Steps.Count - 1)
            {
                Steps.Move(idx, idx + 1);
            }
        }

        [RelayCommand]
        private async Task PickCoordinateAsync()
        {
            if (SelectedStep is ClickStep clickStep)
            {
                var result = await _coordinatePicker.PickCoordinateAsync();
                if (result.HasValue)
                {
                    clickStep.X = result.Value.X;
                    clickStep.Y = result.Value.Y;
                    AddLog($"Lấy tọa độ thành công cho '{clickStep.Name}': ({clickStep.X}, {clickStep.Y})", "INFO");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một bước loại ClickStep để lấy tọa độ.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        [RelayCommand]
        private async Task LoadProfileAsync()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON Profile (*.json)|*.json",
                Title = "Tải cấu hình Profile"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var profile = await _profileRepo.LoadProfileAsync(openFileDialog.FileName);
                    if (profile != null)
                    {
                        ProfileName = profile.Name;
                        ProfileDescription = profile.Description;
                        Steps.Clear();
                        foreach (var step in profile.Steps)
                        {
                            Steps.Add(step);
                        }
                        AddLog($"Đã tải thành công profile: {profile.Name}", "INFO");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tải profile: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private async Task SaveProfileAsync()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON Profile (*.json)|*.json",
                Title = "Lưu cấu hình Profile",
                FileName = string.IsNullOrEmpty(ProfileName) ? "profile.json" : $"{ProfileName}.json"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var profile = new Profile
                    {
                        Name = ProfileName,
                        Description = ProfileDescription,
                        Steps = Steps.ToList()
                    };

                    await _profileRepo.SaveProfileAsync(profile, saveFileDialog.FileName);
                    AddLog($"Đã lưu profile vào {Path.GetFileName(saveFileDialog.FileName)}", "INFO");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể lưu profile: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
