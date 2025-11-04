using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class TransformationNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;
        public int Id { get; set; }
        public List<int> NextNodeIds { get; set; } = new();
        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        // Reshape
        public string TargetShape => TargetShapeBox.Text;

        // ZeroPadding
        public string Padding => PaddingBox.Text;
        public string ZeroPaddingDataFormat => (ZeroPaddingDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // UpSampling
        public string UpSampling1DSize => UpSampling1DSizeBox.Text;
        public string UpSampling2DSize => UpSampling2DSizeBox.Text;
        public string UpSampling2DDataFormat => (UpSampling2DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public string UpSampling2DInterpolation => (UpSampling2DInterpolationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public string UpSampling3DSize => UpSampling3DSizeBox.Text;
        public string UpSampling3DDataFormat => (UpSampling3DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        public TransformationNode(string nodeType)
        {
            this.InitializeComponent();

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };

            // 모든 패널 기본 숨김
            ReshapePanel.Visibility = Visibility.Collapsed;
            ZeroPaddingPanel.Visibility = Visibility.Collapsed;
            UpSampling1DPanel.Visibility = Visibility.Collapsed;
            UpSampling2DPanel.Visibility = Visibility.Collapsed;
            UpSampling3DPanel.Visibility = Visibility.Collapsed;

            // nodeType에 맞는 패널만 표시
            switch (nodeType)
            {
                case "Reshape":
                    ReshapePanel.Visibility = Visibility.Visible;
                    break;
                case "ZeroPadding1D":
                case "ZeroPadding2D":
                case "ZeroPadding3D":
                    ZeroPaddingPanel.Visibility = Visibility.Visible;
                    break;
                case "UpSampling1D":
                    UpSampling1DPanel.Visibility = Visibility.Visible;
                    break;
                case "UpSampling2D":
                    UpSampling2DPanel.Visibility = Visibility.Visible;
                    break;
                case "UpSampling3D":
                    UpSampling3DPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleOptions();
        }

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
            if (ReshapePanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["Type"] = "Reshape",
                    ["TargetShape"] = TargetShapeBox.Text
                };
            }
            else if (ZeroPaddingPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["Type"] = "ZeroPadding",
                    ["Padding"] = PaddingBox.Text,
                    ["ZeroPaddingDataFormat"] = ZeroPaddingDataFormatBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : ""
                };
            }
            else if (UpSampling1DPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["Type"] = "UpSampling1D",
                    ["UpSampling1DSize"] = UpSampling1DSizeBox.Text
                };
            }
            else if (UpSampling2DPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["Type"] = "UpSampling2D",
                    ["UpSampling2DSize"] = UpSampling2DSizeBox.Text,
                    ["UpSampling2DDataFormat"] = UpSampling2DDataFormatBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : "",
                    ["UpSampling2DInterpolation"] = UpSampling2DInterpolationBox.SelectedItem is ComboBoxItem item2 ? item2.Content?.ToString() ?? "" : ""
                };
            }
            else if (UpSampling3DPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["Type"] = "UpSampling3D",
                    ["UpSampling3DSize"] = UpSampling3DSizeBox.Text,
                    ["UpSampling3DDataFormat"] = UpSampling3DDataFormatBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : ""
                };
            }

            return new Dictionary<string, object>();
        }

        public void SetOptions(Dictionary<string, object> options)
        {
            void SetTextBox(TextBox box, string key)
            {
                if (options.TryGetValue(key, out var val)) box.Text = val?.ToString() ?? "";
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

            // 모든 패널 숨기기
            ReshapePanel.Visibility = Visibility.Collapsed;
            ZeroPaddingPanel.Visibility = Visibility.Collapsed;
            UpSampling1DPanel.Visibility = Visibility.Collapsed;
            UpSampling2DPanel.Visibility = Visibility.Collapsed;
            UpSampling3DPanel.Visibility = Visibility.Collapsed;

            if (!options.TryGetValue("Type", out var typeObj)) return;
            string type = typeObj?.ToString() ?? "";

            switch (type)
            {
                case "Reshape":
                    ReshapePanel.Visibility = Visibility.Visible;
                    SetTextBox(TargetShapeBox, "TargetShape");
                    break;
                case "ZeroPadding":
                    ZeroPaddingPanel.Visibility = Visibility.Visible;
                    SetTextBox(PaddingBox, "Padding");
                    SetComboBox(ZeroPaddingDataFormatBox, "ZeroPaddingDataFormat");
                    break;
                case "UpSampling1D":
                    UpSampling1DPanel.Visibility = Visibility.Visible;
                    SetTextBox(UpSampling1DSizeBox, "UpSampling1DSize");
                    break;
                case "UpSampling2D":
                    UpSampling2DPanel.Visibility = Visibility.Visible;
                    SetTextBox(UpSampling2DSizeBox, "UpSampling2DSize");
                    SetComboBox(UpSampling2DDataFormatBox, "UpSampling2DDataFormat");
                    SetComboBox(UpSampling2DInterpolationBox, "UpSampling2DInterpolation");
                    break;
                case "UpSampling3D":
                    UpSampling3DPanel.Visibility = Visibility.Visible;
                    SetTextBox(UpSampling3DSizeBox, "UpSampling3DSize");
                    SetComboBox(UpSampling3DDataFormatBox, "UpSampling3DDataFormat");
                    break;
            }
        }

    }
}
