using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private TimeSpan _workDuration = TimeSpan.FromMinutes(25);
    private TimeSpan _breakDuration = TimeSpan.FromMinutes(5);
    private TimeSpan _remainingTime = TimeSpan.FromMinutes(25);
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private int _cycles;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingTime > TimeSpan.Zero)
        {
            _remainingTime -= TimeSpan.FromSeconds(1);
        }

        if (_remainingTime <= TimeSpan.Zero)
        {
            if (_isWorkPhase)
            {
                _cycles++;
                _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
                HistoryList.ItemsSource = _history.ToArray();
                _isWorkPhase = false;
                _remainingTime = _breakDuration;
            }
            else
            {
                _timer.Stop();
                _isRunning = false;
                _isWorkPhase = true;
                _remainingTime = _workDuration;
                StartPauseButton.Content = "Start";
            }
        }

        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
        }
        else
        {
            if (_remainingTime <= TimeSpan.Zero)
            {
                _remainingTime = _isWorkPhase ? _workDuration : _breakDuration;
            }

            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
        }

        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        ApplyWorkInput();
        ApplyBreakInput();
        _remainingTime = _workDuration;
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnWorkMinutesChanged(object? sender, TextChangedEventArgs e)
    {
        if (ApplyWorkInput() && !_isRunning && _isWorkPhase)
        {
            _remainingTime = _workDuration;
            UpdateDisplay();
        }
    }

    private void OnBreakMinutesChanged(object? sender, TextChangedEventArgs e)
    {
        if (ApplyBreakInput() && !_isRunning && !_isWorkPhase)
        {
            _remainingTime = _breakDuration;
            UpdateDisplay();
        }
    }

    private bool ApplyWorkInput()
    {
        if (WorkMinutesInput is null)
        {
            return false;
        }

        if (TryParseMinutes(WorkMinutesInput.Text, out TimeSpan parsed))
        {
            _workDuration = parsed;
            if (ValidationText is not null)
            {
                ValidationText.Text = string.Empty;
            }
            return true;
        }

        if (ValidationText is not null)
        {
            ValidationText.Text = "Nieprawidłowy czas pracy (użyj liczby dodatniej).";
        }
        return false;
    }

    private bool ApplyBreakInput()
    {
        if (BreakMinutesInput is null)
        {
            return false;
        }

        if (TryParseMinutes(BreakMinutesInput.Text, out TimeSpan parsed))
        {
            _breakDuration = parsed;
            if (ValidationText is not null)
            {
                ValidationText.Text = string.Empty;
            }
            return true;
        }

        if (ValidationText is not null)
        {
            ValidationText.Text = "Nieprawidłowy czas przerwy (użyj liczby dodatniej).";
        }
        return false;
    }

    private static bool TryParseMinutes(string? text, out TimeSpan duration)
    {
        duration = TimeSpan.Zero;
        if (double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out double minutes)
            && minutes > 0
            && minutes <= 999)
        {
            duration = TimeSpan.FromSeconds(Math.Round(minutes * 60));
            return duration > TimeSpan.Zero;
        }

        return false;
    }

    private void UpdateDisplay()
    {
        if (TimerText is null || PhaseText is null || CyclesText is null)
        {
            return;
        }

        TimerText.Text = FormatTime(_remainingTime);
        PhaseText.Text = _isWorkPhase ? "Tryb: Praca" : "Tryb: Przerwa";
        CyclesText.Text = _cycles.ToString(CultureInfo.CurrentCulture);
    }

    private static string FormatTime(TimeSpan time)
    {
        int totalMinutes = (int)Math.Floor(time.TotalMinutes);
        int seconds = time.Seconds;
        return $"{totalMinutes:D2}:{seconds:D2}";
    }
}
