using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class ConvolutionNode : UserControl, ICanvasNode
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

        // Conv1D/2D/3D
        public string Filters => FiltersBox.Text;
        public string KernelSize => KernelBox.Text;
        public string Strides => StridesBox.Text;
        public string Padding => (PaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public string Activation => (ActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // SeparableConv1D/2D
        public string SepFilters => SepFiltersBox.Text;
        public string SepKernelSize => SepKernelBox.Text;
        public string SepStrides => SepStridesBox.Text;
        public string SepPadding => (SepPaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public string DepthMultiplier => DepthMultiplierBox.Text;
        public string SepActivation => (SepActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // ✅ 기본 생성자
        public ConvolutionNode()
        {
            this.InitializeComponent();
            SetupNodeBorderEffects();
        }

        // ✅ 타입 전달 생성자
        public ConvolutionNode(string type) : this()
        {
            InitializeByType(type);
        }

        // ✅ 공통 hover 효과
        private void SetupNodeBorderEffects()
        {
            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };
        }

        // ✅ 타입별 UI 전환
        private void InitializeByType(string type)
        {
            Title = type;

            switch (type)
            {
                case "Conv1D":
                case "Conv2D":
                case "Conv3D":
                    ConvPanel.Visibility = Visibility.Visible;
                    SeparableConvPanel.Visibility = Visibility.Collapsed;
                    break;

                case "SeparableConv1D":
                case "SeparableConv2D":
                    ConvPanel.Visibility = Visibility.Collapsed;
                    SeparableConvPanel.Visibility = Visibility.Visible;
                    break;

                default:
                    ConvPanel.Visibility = Visibility.Collapsed;
                    SeparableConvPanel.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        // ✅ 옵션 접기/펼치기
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
        public Dictionary<string, object> GetOptions()
        {
            if (ConvPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["filters"] = FiltersBox.Text,
                    ["kernelsize"] = KernelBox.Text,
                    ["strides"] = StridesBox.Text,
                    ["padding"] = (PaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    ["activation"] = (ActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                };
            }
            else if (SeparableConvPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["filters"] = SepFiltersBox.Text,
                    ["kernelsize"] = SepKernelBox.Text,
                    ["strides"] = SepStridesBox.Text,
                    ["padding"] = (SepPaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    ["depthmultiplier"] = DepthMultiplierBox.Text,
                    ["activation"] = (SepActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                };
            }
            return new();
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

            if (ConvPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(FiltersBox, "filters");
                SetTextBox(KernelBox, "kernelsize");
                SetTextBox(StridesBox, "strides");
                SetComboBox(PaddingBox, "padding");
                SetComboBox(ActivationBox, "activation");
            }
            else if (SeparableConvPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(SepFiltersBox, "filters");
                SetTextBox(SepKernelBox, "kernelsize");
                SetTextBox(SepStridesBox, "strides");
                SetComboBox(SepPaddingBox, "padding");
                SetTextBox(DepthMultiplierBox, "depthmultiplier");
                SetComboBox(SepActivationBox, "activation");
            }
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
    }
}
