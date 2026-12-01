using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly List<string> _history = new();
    private readonly DispatcherTimer _timer;
    private double _workMinutes = 25;
    private double _breakMinutes = 5;
    private int _remainingSeconds;
    private int _cycles;
    private bool _isRunning;
    private bool _isWorkPhase = true;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;

        WorkMinutesBox.TextChanged += (_, _) => OnDurationChanged(isWork: true);
        BreakMinutesBox.TextChanged += (_, _) => OnDurationChanged(isWork: false);

        StartPauseButton.Click += (_, _) => ToggleRunning();
        ResetButton.Click += (_, _) => ResetAll();

        _remainingSeconds = ToSeconds(_workMinutes);
        UpdateDisplay();
    }

    private void ToggleRunning()
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
        }
        else
        {
            if (_remainingSeconds <= 0)
                _remainingSeconds = ToSeconds(_isWorkPhase ? _workMinutes : _breakMinutes);

            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
        }
        UpdateDisplay();
    }

    private void ResetAll()
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _cycles = 0;
        _remainingSeconds = ToSeconds(_workMinutes);
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;

        if (_remainingSeconds > 0)
        {
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            _remainingSeconds = ToSeconds(_breakMinutes);
        }
        else
        {
            _isWorkPhase = true;
            _remainingSeconds = ToSeconds(_workMinutes);
        }

        UpdateDisplay();
    }

    private void OnDurationChanged(bool isWork)
    {
        var box = isWork ? WorkMinutesBox : BreakMinutesBox;
        if (!TryParseMinutes(box.Text, out var minutes))
            return;

        if (isWork) _workMinutes = minutes;
        else _breakMinutes = minutes;

        if (!_isRunning && _isWorkPhase == isWork)
        {
            _remainingSeconds = ToSeconds(minutes);
            UpdateDisplay();
        }
    }

    private static bool TryParseMinutes(string? text, out double minutes)
    {
        minutes = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out minutes)
               && minutes > 0;
    }

    private static int ToSeconds(double minutes) => (int)Math.Round(minutes * 60);

    private void UpdateDisplay()
    {
        TimeDisplay.Text = $"{_remainingSeconds / 60:00}:{_remainingSeconds % 60:00}";
        CycleCountText.Text = $"Skończone cykle: {_cycles}";
        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
    }
}
