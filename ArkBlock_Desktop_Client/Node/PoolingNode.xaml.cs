using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class PoolingNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;
        private string _poolType;
        public int Id { get; set; }
        public List<int> NextNodeIds { get; set; } = new();
        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        // Pooling 옵션
        public string PoolSize => PoolSizeBox.Text;
        public string Strides => StridesBox.Text;
        public string Padding => (PaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // 타입 받는 생성자
        public PoolingNode(string type)
        {
            this.InitializeComponent();
            _poolType = type;

            Title = type;

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };

            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };
        }

        public PoolingNode() : this("Pooling") { }

        private void SettingsButton_Click(object sender, RoutedEventArgs e) => ToggleOptions();

        private void ToggleOptions()
        {
            var duration = new Duration(TimeSpan.FromMilliseconds(200));
            var sb = new Storyboard();

            if (_isExpanded)
            {
                var scaleAnim = new DoubleAnimation { To = 0, Duration = duration };
                Storyboard.SetTarget(scaleAnim, OptionsPanel.RenderTransform);
                Storyboard.SetTargetProperty(scaleAnim, "ScaleY");

                var opacityAnim = new DoubleAnimation { To = 0, Duration = duration };
                Storyboard.SetTarget(opacityAnim, OptionsPanel);
                Storyboard.SetTargetProperty(opacityAnim, "Opacity");

                sb.Children.Add(scaleAnim);
                sb.Children.Add(opacityAnim);
                sb.Begin();

                OptionsPanel.Height = 0;
            }
            else
            {
                OptionsPanel.Height = Double.NaN;
                var scaleAnim = new DoubleAnimation { To = 1, Duration = duration };
                Storyboard.SetTarget(scaleAnim, OptionsPanel.RenderTransform);
                Storyboard.SetTargetProperty(scaleAnim, "ScaleY");

                var opacityAnim = new DoubleAnimation { To = 1, Duration = duration };
                Storyboard.SetTarget(opacityAnim, OptionsPanel);
                Storyboard.SetTargetProperty(opacityAnim, "Opacity");

                sb.Children.Add(scaleAnim);
                sb.Children.Add(opacityAnim);
                sb.Begin();
            }

            _isExpanded = !_isExpanded;
        }

        public void RegisterPortEvents(PointerEventHandler pressed, PointerEventHandler entered, PointerEventHandler exited)
        {
            TopPortEllipse.PointerPressed += pressed;
            BottomPortEllipse.PointerPressed += pressed;
            TopPortEllipse.PointerEntered += entered;
            BottomPortEllipse.PointerEntered += entered;
            TopPortEllipse.PointerExited += exited;
            BottomPortEllipse.PointerExited += exited;
        }

        public Dictionary<string, object> GetOptions()
        {
            return new Dictionary<string, object>
            {
                ["PoolSize"] = PoolSizeBox.Text,
                ["Strides"] = StridesBox.Text,
                ["Padding"] = PaddingBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : ""
            };
        }

        public void SetOptions(Dictionary<string, object> options)
        {
            void SetTextBox(TextBox box, string key)
            {
                if (options.TryGetValue(key, out var val))
                    box.Text = val?.ToString() ?? "";
            }

            void SetComboBox(ComboBox combo, string key)
            {
                if (options.TryGetValue(key, out var val))
                {
                    foreach (ComboBoxItem item in combo.Items)
                    {
                        if ((item.Content?.ToString() ?? "") == val?.ToString())
                        {
                            combo.SelectedItem = item;
                            break;
                        }
                    }
                }
            }

            SetTextBox(PoolSizeBox, "PoolSize");
            SetTextBox(StridesBox, "Strides");
            SetComboBox(PaddingBox, "Padding");
        }
    }
}
