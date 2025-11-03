using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;

namespace ArkBlocks.Controls
{
    public sealed partial class NormalizationNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;
        private string _nodeType;

        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        // Dropout
        public string Rate => RateBox.Text;
        public string Seed => SeedBox.Text;

        // BatchNormalization
        public string Axis => AxisBox.Text;
        public string Momentum => MomentumBox.Text;
        public string Epsilon => EpsilonBox.Text;
        public bool Center => CenterBox.IsChecked ?? false;
        public bool Scale => ScaleBox.IsChecked ?? false;
        public string BetaInitializer => BetaInitBox.Text;
        public string GammaInitializer => GammaInitBox.Text;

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
            // 먼저 전부 숨김
            DropoutPanel.Visibility = Visibility.Collapsed;
            BatchNormPanel.Visibility = Visibility.Collapsed;

            // type에 따라 표시할 패널 결정
            switch (_nodeType)
            {
                case "Dropout":
                    DropoutPanel.Visibility = Visibility.Visible;
                    break;

                case "BatchNormalization":
                    BatchNormPanel.Visibility = Visibility.Visible;
                    break;

                default:
                    // 혹시 모르는 잘못된 타입 대비
                    DropoutPanel.Visibility = Visibility.Collapsed;
                    BatchNormPanel.Visibility = Visibility.Collapsed;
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
    }
}
