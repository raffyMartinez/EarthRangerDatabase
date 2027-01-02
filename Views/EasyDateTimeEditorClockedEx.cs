using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;

namespace EarthRangerDatabase.Views
{
    public class EasyDateTimeEditorClockedEx : ITypeEditor
    {
        private enum ClockMode { Hour, Minute }

        private PropertyItem _propertyItem;
        private TextBox _displayBox;
        private Popup _popup;
        private Calendar _calendar;
        private Canvas _clockCanvas;
        private Line _clockHand;
        private Ellipse _handTip;
        private TextBlock _timeHeaderText;
        private TextBlock _modeHintText;

        private ClockMode _mode = ClockMode.Hour;
        private DateTime? _workingValue = null;
        private bool _isDragging = false;
        private bool _suppressCalendarEvent = false;

        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            _propertyItem = propertyItem;

            if (_propertyItem.Value is DateTime dt && dt != DateTime.MinValue)
            {
                _workingValue = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);
            }
            else
            {
                _workingValue = null;
            }

            // 1. Main container inside PropertyGrid cell
            var container = new Grid();
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _displayBox = new TextBox
            {
                IsReadOnly = true,
                VerticalContentAlignment = VerticalAlignment.Center,
                Padding = new Thickness(4, 2, 4, 2),
                //Text = _workingValue.HasValue ? _workingValue.Value.ToString("yyyy-MM-dd HH:mm") : string.Empty
                Text = _workingValue.HasValue ? _workingValue.Value.ToString("MMM-dd-yyyy HH:mm") : string.Empty
            };
            Grid.SetColumn(_displayBox, 0);

            // Clear button to reset back to null/blank
            var clearBtn = new Button
            {
                Content = "✕",
                ToolTip = "Clear date/time",
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(2, 0, 0, 0)
            };
            clearBtn.Click += (s, e) => ClearValue();
            Grid.SetColumn(clearBtn, 1);

            var toggleBtn = new Button
            {
                Content = "🕒",
                Padding = new Thickness(6, 0, 6, 0),
                Margin = new Thickness(2, 0, 0, 0)
            };
            toggleBtn.Click += (s, e) =>
            {
                _mode = ClockMode.Hour;
                SyncCalendarFromWorkingValue();
                UpdateClockVisuals();
                _popup.IsOpen = !_popup.IsOpen;
            };
            Grid.SetColumn(toggleBtn, 2);

            container.Children.Add(_displayBox);
            container.Children.Add(clearBtn);
            container.Children.Add(toggleBtn);

            // 2. Popup content (Calendar + 24h/60m Radial Clock)
            _popup = new Popup
            {
                PlacementTarget = container,
                Placement = PlacementMode.Bottom,
                StaysOpen = false,
                AllowsTransparency = true
            };

            var border = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(4)
            };

            var mainStack = new StackPanel { Orientation = Orientation.Horizontal };

            // Left: Date Picker Calendar (no SelectedDate set when null)
            _calendar = new Calendar
            {
                SelectedDate = _workingValue?.Date,
                DisplayDate = _workingValue?.Date ?? DateTime.Today
            };
            _calendar.SelectedDatesChanged += (s, e) =>
            {
                if (_suppressCalendarEvent) return;

                if (_calendar.SelectedDate.HasValue)
                {
                    var d = _calendar.SelectedDate.Value;
                    int hour = _workingValue?.Hour ?? 0;
                    int minute = _workingValue?.Minute ?? 0;
                    _workingValue = new DateTime(d.Year, d.Month, d.Day, hour, minute, 0);
                    CommitValue();
                    UpdateClockVisuals();
                }
            };
            mainStack.Children.Add(_calendar);

            // Right: Radial Clock Panel
            var clockPanel = new StackPanel
            {
                Margin = new Thickness(12, 0, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            _timeHeaderText = new TextBlock
            {
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 2)
            };

            _modeHintText = new TextBlock
            {
                FontSize = 11,
                Foreground = Brushes.DimGray,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };

            _clockCanvas = new Canvas
            {
                Width = 220,
                Height = 220,
                Background = Brushes.Transparent
            };

            _clockCanvas.MouseLeftButtonDown += ClockCanvas_MouseDown;
            _clockCanvas.MouseMove += ClockCanvas_MouseMove;
            _clockCanvas.MouseLeftButtonUp += ClockCanvas_MouseUp;

            var doneBtn = new Button
            {
                Content = "Done",
                Margin = new Thickness(0, 10, 0, 0),
                Padding = new Thickness(12, 4, 12, 4),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            doneBtn.Click += (s, e) => _popup.IsOpen = false;

            clockPanel.Children.Add(_timeHeaderText);
            clockPanel.Children.Add(_modeHintText);
            clockPanel.Children.Add(_clockCanvas);
            clockPanel.Children.Add(doneBtn);

            mainStack.Children.Add(clockPanel);
            border.Child = mainStack;
            _popup.Child = border;

            UpdateClockVisuals();
            return container;
        }

        private void SyncCalendarFromWorkingValue()
        {
            _suppressCalendarEvent = true;
            try
            {
                _calendar.SelectedDate = _workingValue?.Date;
                _calendar.DisplayDate = _workingValue?.Date ?? DateTime.Today;
            }
            finally
            {
                _suppressCalendarEvent = false;
            }
        }

        private void UpdateClockVisuals()
        {
            _clockCanvas.Children.Clear();
            double center = 110;

            int displayHour = _workingValue?.Hour ?? 0;
            int displayMinute = _workingValue?.Minute ?? 0;

            var face = new Ellipse
            {
                Width = 220,
                Height = 220,
                Fill = new SolidColorBrush(Color.FromRgb(242, 244, 248)),
                Stroke = Brushes.LightGray,
                StrokeThickness = 1
            };
            _clockCanvas.Children.Add(face);

            var pivot = new Ellipse { Width = 8, Height = 8, Fill = Brushes.DodgerBlue };
            Canvas.SetLeft(pivot, center - 4);
            Canvas.SetTop(pivot, center - 4);
            _clockCanvas.Children.Add(pivot);

            _clockHand = new Line
            {
                X1 = center,
                Y1 = center,
                Stroke = Brushes.DodgerBlue,
                StrokeThickness = 2
            };
            _handTip = new Ellipse
            {
                Width = 26,
                Height = 26,
                Fill = new SolidColorBrush(Color.FromArgb(90, 30, 144, 255))
            };

            _clockCanvas.Children.Add(_clockHand);
            _clockCanvas.Children.Add(_handTip);

            if (_mode == ClockMode.Hour)
            {
                _timeHeaderText.Text = $"[{displayHour:D2}]:{displayMinute:D2}";
                _modeHintText.Text = "Drag or click to select Hour (0–23)";

                DrawDialNumbers(12, 88, i => i == 12 ? "00" : i.ToString("D2"));
                DrawDialNumbers(12, 56, i => i == 12 ? "12" : (i + 12).ToString("D2"));

                PositionHandForHour(displayHour);
            }
            else
            {
                _timeHeaderText.Text = $"{displayHour:D2}:[{displayMinute:D2}]";
                _modeHintText.Text = "Drag or click to select Minute (0–59)";

                DrawDialNumbers(12, 88, i => ((i % 12) * 5).ToString("D2"));

                PositionHandForMinute(displayMinute);
            }
        }

        private void DrawDialNumbers(int count, double radius, Func<int, string> labelSelector)
        {
            double center = 110;
            for (int i = 1; i <= count; i++)
            {
                double angleRad = (i * (360.0 / count) - 90) * Math.PI / 180.0;
                double x = center + radius * Math.Cos(angleRad);
                double y = center + radius * Math.Sin(angleRad);

                var tb = new TextBlock
                {
                    Text = labelSelector(i),
                    FontSize = radius < 70 ? 10 : 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.Black,
                    Width = 24,
                    TextAlignment = TextAlignment.Center
                };
                Canvas.SetLeft(tb, x - 12);
                Canvas.SetTop(tb, y - 8);
                _clockCanvas.Children.Add(tb);
            }
        }

        private void PositionHandForHour(int hour)
        {
            bool isInner = hour >= 12;
            double radius = isInner ? 56 : 88;
            int index = hour % 12;
            double angleRad = (index * 30.0 - 90) * Math.PI / 180.0;
            SetHandEndpoint(angleRad, radius);
        }

        private void PositionHandForMinute(int minute)
        {
            double angleRad = (minute * 6.0 - 90) * Math.PI / 180.0;
            SetHandEndpoint(angleRad, 88);
        }

        private void SetHandEndpoint(double angleRad, double radius)
        {
            double center = 110;
            double endX = center + radius * Math.Cos(angleRad);
            double endY = center + radius * Math.Sin(angleRad);

            _clockHand.X2 = endX;
            _clockHand.Y2 = endY;
            Canvas.SetLeft(_handTip, endX - 13);
            Canvas.SetTop(_handTip, endY - 13);
        }

        private void ClockCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _clockCanvas.CaptureMouse();
            UpdateTimeFromPoint(e.GetPosition(_clockCanvas));
        }

        private void ClockCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                UpdateTimeFromPoint(e.GetPosition(_clockCanvas));
            }
        }

        private void ClockCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging) return;
            _isDragging = false;
            _clockCanvas.ReleaseMouseCapture();

            if (_mode == ClockMode.Hour)
            {
                _mode = ClockMode.Minute;
                UpdateClockVisuals();
            }
            else
            {
                _popup.IsOpen = false;
            }
        }

        private void UpdateTimeFromPoint(Point pt)
        {
            double dx = pt.X - 110;
            double dy = pt.Y - 110;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            double angleDeg = Math.Atan2(dy, dx) * 180.0 / Math.PI + 90.0;
            if (angleDeg < 0) angleDeg += 360.0;

            // If user rotates the clock before picking a date, default the date to Today
            DateTime baseDate = _workingValue?.Date ?? DateTime.Today;
            int hour = _workingValue?.Hour ?? 0;
            int minute = _workingValue?.Minute ?? 0;

            if (_mode == ClockMode.Hour)
            {
                int sector = (int)Math.Round(angleDeg / 30.0) % 12;
                bool isInnerRing = distance < 72;
                hour = isInnerRing ? sector + 12 : sector;
            }
            else
            {
                minute = (int)Math.Round(angleDeg / 6.0) % 60;
            }

            _workingValue = new DateTime(baseDate.Year, baseDate.Month, baseDate.Day, hour, minute, 0);
            SyncCalendarFromWorkingValue();
            CommitValue();
            UpdateClockVisuals();
        }

        private void CommitValue()
        {
            //Text = _workingValue.HasValue ? _workingValue.Value.ToString("mmm-dd-yyyy HH:mm") : string.Empty
            //_displayBox.Text = _workingValue.HasValue ? _workingValue.Value.ToString("yyyy-MM-dd HH:mm") : string.Empty;
            _displayBox.Text = _workingValue.HasValue ? _workingValue.Value.ToString("MMM-dd-yyyy HH:mm") : string.Empty;
            _propertyItem.Value = _workingValue;
        }

        private void ClearValue()
        {
            _workingValue = null;
            SyncCalendarFromWorkingValue();
            _displayBox.Text = string.Empty;
            _propertyItem.Value = null;
            UpdateClockVisuals();
        }
    }

}
