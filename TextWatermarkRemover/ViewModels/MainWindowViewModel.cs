using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using TextWatermarkRemover.Infrastructure;
using TextWatermarkRemover.Models;

namespace TextWatermarkRemover.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly Dictionary<char, CharInfo> _suspectMap;
    private readonly Dictionary<char, string> _suspectReplacementMap;

    private readonly Dictionary<char, CharInfo> _watermarkMap;
    private bool _includeAiSuspects = true;
    private string _inputText = string.Empty;
    private bool _isPreviewVisible;
    private bool _isStatusVisible;
    private string _outputText = string.Empty;
    private FlowDocument _previewDocument = new();
    private bool _replaceAiSuspects = true;
    private Brush _statusBackground = Brushes.Transparent;
    private string _statusMessage = string.Empty;

    public MainWindowViewModel()
    {
        (_watermarkMap, _suspectMap, _suspectReplacementMap) = CharMaps.Build();
        PopulateLegend(_watermarkMap);

        CopyCommand = new RelayCommand(CopyOutput);
    }

    public ObservableCollection<LegendItem> LegendItems { get; } = [];

    public string InputText
    {
        get => _inputText;
        set
        {
            if (Set(ref _inputText, value))
            {
                Recompute();
            }
        }
    }

    public string OutputText
    {
        get => _outputText;
        private set => Set(ref _outputText, value);
    }

    public FlowDocument PreviewDocument
    {
        get => _previewDocument;
        private set => Set(ref _previewDocument, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => Set(ref _statusMessage, value);
    }

    public Brush StatusBackground
    {
        get => _statusBackground;
        private set => Set(ref _statusBackground, value);
    }

    public bool IsPreviewVisible
    {
        get => _isPreviewVisible;
        private set => Set(ref _isPreviewVisible, value);
    }

    public bool IsStatusVisible
    {
        get => _isStatusVisible;
        private set => Set(ref _isStatusVisible, value);
    }

    public bool IncludeAiSuspects
    {
        get => _includeAiSuspects;
        set
        {
            if (Set(ref _includeAiSuspects, value))
            {
                Recompute();
            }
        }
    }

    public bool ReplaceAiSuspects
    {
        get => _replaceAiSuspects;
        set
        {
            if (Set(ref _replaceAiSuspects, value))
            {
                Recompute();
            }
        }
    }

    public ICommand CopyCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void CopyOutput()
    {
        if (!string.IsNullOrWhiteSpace(OutputText))
        {
            Clipboard.SetText(OutputText);
            MessageBox.Show("Cleaned text copied to clipboard!", "Copied",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            MessageBox.Show("No processed text to copy.", "Nothing to copy",
                MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }
    }

    private void Recompute()
    {
        string text = InputText;
        var active = new Dictionary<char, CharInfo>(_watermarkMap);
        if (IncludeAiSuspects)
        {
            foreach (var kv in _suspectMap)
            {
                active[kv.Key] = kv.Value;
            }
        }

        PopulateLegend(active);

        if (string.IsNullOrEmpty(text))
        {
            OutputText = string.Empty;
            PreviewDocument = new FlowDocument();
            IsPreviewVisible = false;
            IsStatusVisible = false;
            return;
        }

        var counts = new Dictionary<string, int>();
        var cleaned = new StringBuilder();

        var doc = new FlowDocument
        {
            PagePadding = new Thickness(0),
            TextAlignment = TextAlignment.Left,
            ColumnWidth = double.PositiveInfinity,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 13 // closer to TextBox visual size
        };

        var para = new Paragraph { LineHeight = double.NaN };
        doc.Blocks.Add(para);

        var sb = new StringBuilder(); // accumulate normal chars

        foreach (char ch in text)
        {
            if (active.TryGetValue(ch, out var info))
            {
                // flush buffered normal chars
                if (sb.Length > 0)
                {
                    para.Inlines.Add(new Run(sb.ToString()));
                    sb.Clear();
                }

                counts[info.Label] = counts.TryGetValue(info.Label, out int c) ? c + 1 : 1;

                if (IncludeAiSuspects && ReplaceAiSuspects && _suspectReplacementMap.TryGetValue(ch, out string? repl))
                {
                    cleaned.Append(repl);
                }

                para.Inlines.Add(new Run($"[{info.Label}]")
                {
                    Foreground = Brushes.IndianRed,
                    FontWeight = FontWeights.Bold
                });
            }
            else
            {
                cleaned.Append(ch);
                sb.Append(ch);
            }
        }

        // flush any trailing normal chars
        if (sb.Length > 0)
        {
            para.Inlines.Add(new Run(sb.ToString()));
        }

        OutputText = cleaned.ToString();
        PreviewDocument = doc;

        int total = counts.Values.Sum();
        if (total > 0)
        {
            IsPreviewVisible = true;
            StatusMessage = $"✅ Detected and removed {total} hidden watermark character(s): " +
                            string.Join(", ", counts.Select(kv => $"{kv.Value} × {kv.Key}"));
            StatusBackground = new SolidColorBrush(Color.FromRgb(255, 247, 230));
        }
        else
        {
            IsPreviewVisible = false;
            StatusMessage = "🎉 No hidden watermarks detected. Your text is already clean!";
            StatusBackground = new SolidColorBrush(Color.FromRgb(236, 253, 245));
        }

        IsStatusVisible = true;
    }

    private void PopulateLegend(Dictionary<char, CharInfo> map)
    {
        LegendItems.Clear();
        foreach (var kv in map)
        {
            int cp = char.ConvertToUtf32(kv.Key.ToString(), 0);
            LegendItems.Add(new LegendItem($"[{kv.Value.Label}]", $"U+{cp:X4}", kv.Value.Description));
        }
    }

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }
}