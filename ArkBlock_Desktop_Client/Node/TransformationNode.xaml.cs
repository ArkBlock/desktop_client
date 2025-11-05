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
        private string _nodeType;
         
        public int Id { get; set; } = 0;
        public List<int> NextNodeIds { get; set; } = new();
        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        public TransformationNode(string nodeType)
        {
            this.InitializeComponent();
            _nodeType = nodeType;
            Title = nodeType;

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };

            UpdatePanelVisibility();
        }

        private void UpdatePanelVisibility()
        {
            ReshapePanel.Visibility = Visibility.Collapsed;
            ZeroPaddingPanel.Visibility = Visibility.Collapsed;
            UpSampling1DPanel.Visibility = Visibility.Collapsed;
            UpSampling2DPanel.Visibility = Visibility.Collapsed;
            UpSampling3DPanel.Visibility = Visibility.Collapsed;

            switch (_nodeType)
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
            var dict = new Dictionary<string, object>();

            switch (_nodeType)
            {
                case "Reshape":
                    dict["targetshape"] = TargetShapeBox.Text;
                    break;

                case "ZeroPadding1D":
                case "ZeroPadding2D":
                case "ZeroPadding3D":
                    dict["padding"] = PaddingBox.Text;
                    dict["dataformat"] = (ZeroPaddingDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                    break;

                case "UpSampling1D":
                    dict["size"] = UpSampling1DSizeBox.Text;
                    break;

                case "UpSampling2D":
                    dict["size"] = UpSampling2DSizeBox.Text;
                    dict["dataformat"] = (UpSampling2DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                    dict["interpolation"] = (UpSampling2DInterpolationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                    break;

                case "UpSampling3D":
                    dict["size"] = UpSampling3DSizeBox.Text;
                    dict["dataformat"] = (UpSampling3DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                    break;
            }

            return dict;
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

            switch (_nodeType)
            {
                case "Reshape":
                    SetTextBox(TargetShapeBox, "targetshape");
                    break;

                case "ZeroPadding1D":
                case "ZeroPadding2D":
                case "ZeroPadding3D":
                    SetTextBox(PaddingBox, "padding");
                    SetComboBox(ZeroPaddingDataFormatBox, "dataformat");
                    break;

                case "UpSampling1D":
                    SetTextBox(UpSampling1DSizeBox, "size");
                    break;

                case "UpSampling2D":
                    SetTextBox(UpSampling2DSizeBox, "size");
                    SetComboBox(UpSampling2DDataFormatBox, "dataformat");
                    SetComboBox(UpSampling2DInterpolationBox, "interpolation");
                    break;

                case "UpSampling3D":
                    SetTextBox(UpSampling3DSizeBox, "size");
                    SetComboBox(UpSampling3DDataFormatBox, "dataformat");
                    break;
            }
        }
    }
}
