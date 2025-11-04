using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class NormalizationNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;

        private string _nodeType;

        public int Id { get; set; }
        public List<int> NextNodeIds { get; set; } = new();
        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        // type을 받아서 해당 옵션만 표시하도록 하는 생성자
        public NormalizationNode(string type)
        {
            this.InitializeComponent();
            _nodeType = type;

            Title = type;
            UpdatePanelVisibility();

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };
        }

        private void UpdatePanelVisibility()
        {
            DropoutPanel.Visibility = Visibility.Collapsed;
            BatchNormPanel.Visibility = Visibility.Collapsed;

            switch (_nodeType)
            {
                case "Dropout":
                    DropoutPanel.Visibility = Visibility.Visible;
                    break;
                case "BatchNormalization":
                    BatchNormPanel.Visibility = Visibility.Visible;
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

        // -------------------
        // ✅ Hyperparameters 접근용
        // -------------------
        public Dictionary<string, object> GetOptions()
        {
            var dict = new Dictionary<string, object>();

            if (_nodeType == "Dropout")
            {
                dict["Rate"] = RateBox.Text;
                dict["Seed"] = SeedBox.Text;
            }
            else if (_nodeType == "BatchNormalization")
            {
                dict["Axis"] = AxisBox.Text;
                dict["Momentum"] = MomentumBox.Text;
                dict["Epsilon"] = EpsilonBox.Text;
                dict["Center"] = CenterBox.IsChecked ?? false;
                dict["Scale"] = ScaleBox.IsChecked ?? false;
                dict["BetaInitializer"] = BetaInitBox.Text;
                dict["GammaInitializer"] = GammaInitBox.Text;
            }

            return dict;
        }

        public void SetOptions(Dictionary<string, object> options)
        {
            void SetTextBox(TextBox box, string key)
            {
                if (options.TryGetValue(key, out var val))
                    box.Text = val?.ToString() ?? "";
            }

            void SetCheckBox(CheckBox box, string key)
            {
                if (options.TryGetValue(key, out var val))
                    box.IsChecked = val is bool b ? b : bool.TryParse(val?.ToString(), out var parsed) && parsed;
            }

            if (_nodeType == "Dropout")
            {
                SetTextBox(RateBox, "Rate");
                SetTextBox(SeedBox, "Seed");
            }
            else if (_nodeType == "BatchNormalization")
            {
                SetTextBox(AxisBox, "Axis");
                SetTextBox(MomentumBox, "Momentum");
                SetTextBox(EpsilonBox, "Epsilon");
                SetCheckBox(CenterBox, "Center");
                SetCheckBox(ScaleBox, "Scale");
                SetTextBox(BetaInitBox, "BetaInitializer");
                SetTextBox(GammaInitBox, "GammaInitializer");
            }
        }
    }
}
