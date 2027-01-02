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
    public class EasyDateEditor : EasyDateTimeEditorClocked
    {
        public EasyDateEditor()
        {
            DateOnly = true;
        }
    }

    public class EasyDateTimeEditorClocked : ITypeEditor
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

        private Brush _defaultBorderBrush;
        private Thickness _defaultBorderThickness;

        //private bool _suppressTextFormat = false;

        public bool DateOnly { get; set; } = false;

        /// <summary>
        /// Optional override for the textbox display format.
        /// Defaults to "MMM d, yyyy" (DateOnly) or "MMM d, yyyy HH:mm" (DateTime).
        /// </summary>
        public string CustomDateFormat { get; set; }

        private string DisplayFormat
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(CustomDateFormat))
                    return CustomDateFormat;

                return DateOnly ? "MMM d, yyyy" : "MMM d, yyyy HH:mm";
            }
        }

        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            _propertyItem = propertyItem;

            if (_propertyItem.Value is DateTime dt && dt != DateTime.MinValue)
            {
                _workingValue = DateOnly
                    ? new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0)
                    : new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);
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

            //_displayBox = new TextBox
            //{
            //    IsReadOnly = true,
            //    VerticalContentAlignment = VerticalAlignment.Center,
            //    Padding = new Thickness(4, 2, 4, 2),
            //    Text = _workingValue.HasValue ? _workingValue.Value.ToString(DisplayFormat) : string.Empty
            //};
            //Grid.SetColumn(_displayBox, 0);

            _displayBox = new TextBox
            {
                IsReadOnly=false,
                VerticalContentAlignment = VerticalAlignment.Center,
                Padding = new Thickness(4, 2, 4, 2),
                Text = _workingValue.HasValue ? _workingValue.Value.ToString(DisplayFormat) : string.Empty
            };
            //_displayBox.PreviewTextInput += DisplayBox_PreviewTextInput;
            //_displayBox.PreviewKeyDown += DisplayBox_PreviewKeyDown;
            //_displayBox.TextChanged += DisplayBox_TextChanged;
            //DataObject.AddPastingHandler(_displayBox, DisplayBox_Pasting);

            _displayBox.LostFocus += (s, e) => TryParseAndCommitText();
            _displayBox = new TextBox
            {
                VerticalContentAlignment = VerticalAlignment.Center,
                Padding = new Thickness(4, 2, 4, 2),
                Text = _workingValue.HasValue ? _workingValue.Value.ToString(DisplayFormat) : string.Empty
            };

            _displayBox.LostFocus += (s, e) => TryParseAndCommitText();
            _displayBox.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    TryParseAndCommitText();
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    ClearValidationError();
                    _displayBox.Text = _workingValue.HasValue ? _workingValue.Value.ToString(DisplayFormat) : string.Empty;
                    _displayBox.CaretIndex = _displayBox.Text.Length;
                    e.Handled = true;
                }
            };
            _defaultBorderBrush = _displayBox.BorderBrush;
            _defaultBorderThickness = _displayBox.BorderThickness;
            Grid.SetColumn(_displayBox, 0);

            var clearBtn = new Button
            {
                Content = "✕",
                ToolTip = DateOnly ? "Clear date" : "Clear date/time",
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(2, 0, 0, 0)
            };
            clearBtn.Click += (s, e) => ClearValue();
            Grid.SetColumn(clearBtn, 1);

            var toggleBtn = new Button
            {
                Content = DateOnly ? "📅" : "🕒",
                Padding = new Thickness(6, 0, 6, 0),
                Margin = new Thickness(2, 0, 0, 0)
            };
            toggleBtn.Click += (s, e) =>
            {
                _mode = ClockMode.Hour;
                SyncCalendarFromWorkingValue();
                if (!DateOnly)
                {
                    UpdateClockVisuals();
                }
                _popup.IsOpen = !_popup.IsOpen;
            };
            Grid.SetColumn(toggleBtn, 2);

            container.Children.Add(_displayBox);
            container.Children.Add(clearBtn);
            container.Children.Add(toggleBtn);

            // 2. Popup content (Calendar + optional 24h/60m Radial Clock)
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

            // Left: Date Picker Calendar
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
                    int hour = DateOnly ? 0 : (_workingValue?.Hour ?? 0);
                    int minute = DateOnly ? 0 : (_workingValue?.Minute ?? 0);

                    _workingValue = new DateTime(d.Year, d.Month, d.Day, hour, minute, 0);
                    CommitValue();

                    if (DateOnly)
                    {
                        // Release mouse capture from Calendar day button before closing popup
                        Mouse.Capture(null);
                        _popup.IsOpen = false;
                    }
                    else
                    {
                        UpdateClockVisuals();
                    }
                }
            };
            mainStack.Children.Add(_calendar);

            // Right: Radial Clock Panel (only built when DateOnly is false)
            if (!DateOnly)
            {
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
                UpdateClockVisuals();
            }

            border.Child = mainStack;
            _popup.Child = border;

            return container;
        }

        private void SetValidationError(string message)
        {
            _displayBox.BorderBrush = Brushes.Crimson;
            _displayBox.BorderThickness = new Thickness(1.5);
            _displayBox.ToolTip = message;
        }

        private void ClearValidationError()
        {
            _displayBox.BorderBrush = _defaultBorderBrush;
            _displayBox.BorderThickness = _defaultBorderThickness;
            _displayBox.ToolTip = null;
        }
        //private void DisplayBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        //{
        //    // Allow only numeric digits (separators are inserted automatically)
        //    foreach (char c in e.Text)
        //    {
        //        if (!char.IsDigit(c))
        //        {
        //            e.Handled = true;
        //            return;
        //        }
        //    }
        //}

        //private void DisplayBox_PreviewKeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Key == Key.Space)
        //    {
        //        e.Handled = true;
        //        return;
        //    }

        //    // If Backspace is pressed right after a separator ('-', ' ', ':'), delete the digit before it
        //    if (e.Key == Key.Back && _displayBox.SelectionLength == 0 && _displayBox.CaretIndex > 0)
        //    {
        //        int caret = _displayBox.CaretIndex;
        //        char prevChar = _displayBox.Text[caret - 1];
        //        if ((prevChar == '-' || prevChar == ' ' || prevChar == ':') && caret >= 2)
        //        {
        //            _suppressTextFormat = true;
        //            string rawBefore = ExtractDigits(_displayBox.Text.Substring(0, caret - 1));
        //            string rawAfter = ExtractDigits(_displayBox.Text.Substring(caret));
        //            string combined = rawBefore.Length > 0 ? rawBefore.Substring(0, rawBefore.Length - 1) + rawAfter : rawAfter;

        //            _displayBox.Text = FormatDigits(combined);
        //            _displayBox.CaretIndex = MapDigitIndexToFormattedCaret(combined.Length - rawAfter.Length);
        //            _suppressTextFormat = false;
        //            e.Handled = true;
        //        }
        //    }
        //}

        //private void DisplayBox_Pasting(object sender, DataObjectPastingEventArgs e)
        //{
        //    if (e.DataObject.GetDataPresent(typeof(string)))
        //    {
        //        string pastedText = (string)e.DataObject.GetData(typeof(string));
        //        string digits = ExtractDigits(pastedText);
        //        if (string.IsNullOrEmpty(digits))
        //        {
        //            e.CancelCommand();
        //            return;
        //        }

        //        _suppressTextFormat = true;
        //        _displayBox.Text = FormatDigits(digits);
        //        _displayBox.CaretIndex = _displayBox.Text.Length;
        //        _suppressTextFormat = false;
        //        e.CancelCommand();
        //    }
        //    else
        //    {
        //        e.CancelCommand();
        //    }
        //}

        //private void DisplayBox_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    if (_suppressTextFormat) return;

        //    int oldCaret = _displayBox.CaretIndex;
        //    int digitsBeforeCaret = ExtractDigits(_displayBox.Text.Substring(0, Math.Min(oldCaret, _displayBox.Text.Length))).Length;
        //    string allDigits = ExtractDigits(_displayBox.Text);

        //    string formatted = FormatDigits(allDigits);
        //    if (_displayBox.Text != formatted)
        //    {
        //        _suppressTextFormat = true;
        //        _displayBox.Text = formatted;
        //        _displayBox.CaretIndex = MapDigitIndexToFormattedCaret(digitsBeforeCaret);
        //        _suppressTextFormat = false;
        //    }

        //    // Auto-commit as soon as a complete valid date/datetime is typed
        //    int requiredDigits = DateOnly ? 8 : 12;
        //    if (allDigits.Length == requiredDigits)
        //    {
        //        TryParseAndCommitText();
        //    }
        //}

        //private string ExtractDigits(string text)
        //{
        //    if (string.IsNullOrEmpty(text)) return string.Empty;
        //    int maxDigits = DateOnly ? 8 : 12;
        //    var sb = new System.Text.StringBuilder(maxDigits);
        //    foreach (char c in text)
        //    {
        //        if (char.IsDigit(c))
        //        {
        //            sb.Append(c);
        //            if (sb.Length == maxDigits) break;
        //        }
        //    }
        //    return sb.ToString();
        //}

        //private string FormatDigits(string digits)
        //{
        //    if (string.IsNullOrEmpty(digits)) return string.Empty;

        //    var sb = new System.Text.StringBuilder();
        //    for (int i = 0; i < digits.Length; i++)
        //    {
        //        if (i == 4 || i == 6) sb.Append('-');
        //        else if (!DateOnly && i == 8) sb.Append(' ');
        //        else if (!DateOnly && i == 10) sb.Append(':');

        //        sb.Append(digits[i]);
        //    }
        //    return sb.ToString();
        //}

        //private int MapDigitIndexToFormattedCaret(int digitCount)
        //{
        //    if (digitCount <= 0) return 0;
        //    int pos = digitCount;
        //    if (digitCount > 4) pos++; // after first '-'
        //    if (digitCount > 6) pos++; // after second '-'
        //    if (!DateOnly && digitCount > 8) pos++;  // after ' '
        //    if (!DateOnly && digitCount > 10) pos++; // after ':'
        //    return Math.Min(pos, _displayBox.Text.Length);
        //}

        private void TryParseAndCommitText()
        {
            string input = _displayBox.Text?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                ClearValidationError();
                ClearValue();
                return;
            }

            string[] acceptedFormats = DateOnly
                ? new[]
                  {
              "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd",
              "MMM d, yyyy", "MMM d yyyy", "MMMM d, yyyy", "MMMM d yyyy",
              "MMM-d-yyyy", "MMMM-d-yyyy", "d-MMM-yyyy", "dd-MMM-yyyy",
              "MM/dd/yyyy", "M/d/yyyy", "dd/MM/yyyy", "d/M/yyyy",
              "MM-dd-yyyy", "M-d-yyyy"
                  }
                : new[]
                  {
              "yyyy-MM-dd HH:mm", "yyyy-MM-dd H:mm", "yyyy/MM/dd HH:mm",
              "MMM d, yyyy HH:mm", "MMM d, yyyy h:mm tt",
              "MMM-d-yyyy HH:mm", "MMM-d-yyyy h:mm tt",
              "MM/dd/yyyy HH:mm", "M/d/yyyy HH:mm",
              "yyyy-MM-dd", "MMM d, yyyy", "MMM-d-yyyy"
                  };

            if (DateTime.TryParseExact(input, acceptedFormats, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.AllowWhiteSpaces, out DateTime parsed) ||
                DateTime.TryParse(input, System.Globalization.CultureInfo.CurrentCulture,
                    System.Globalization.DateTimeStyles.AllowWhiteSpaces, out parsed))
            {
                ClearValidationError();

                _workingValue = DateOnly
                    ? new DateTime(parsed.Year, parsed.Month, parsed.Day, 0, 0, 0)
                    : new DateTime(parsed.Year, parsed.Month, parsed.Day, parsed.Hour, parsed.Minute, 0);

                SyncCalendarFromWorkingValue();
                CommitValue();
                if (!DateOnly)
                {
                    UpdateClockVisuals();
                }
            }
            else
            {
                string example = DateOnly ? "Jan 7, 2025 or Jan-7-2026" : "Jan 7, 2025 14:30";
                SetValidationError($"Invalid date format. Try e.g. {example}");
            }
        }


        private void ClockCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                UpdateTimeFromPoint(e.GetPosition(_clockCanvas));
            }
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
            if (DateOnly || _clockCanvas == null) return;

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

        private void ClockCanvas_MouseMove(object sender, MouseButtonEventArgs e)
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
            ClearValidationError();
            _displayBox.Text = _workingValue.HasValue ? _workingValue.Value.ToString(DisplayFormat) : string.Empty;
            _propertyItem.Value = _workingValue;
        }

        private void ClearValue()
        {
            ClearValidationError();
            _workingValue = null;
            SyncCalendarFromWorkingValue();
            _displayBox.Text = string.Empty;
            _propertyItem.Value = null;
            UpdateClockVisuals();
        }
    }

}