using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace digitalclock;

public partial class MainWindow : Window
{
    private DispatcherTimer _timer;


    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromSeconds(1)  
        };

        _timer.Tick += timeTick;
        _timer.Start();
        
    }

    private void timeTick(object? sender, EventArgs e)
    {
        string timeText = DateTime.Now.ToString("h:m:s");

        dateText.Text = timeText;
    }
}