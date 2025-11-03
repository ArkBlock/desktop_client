using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;

namespace ArkBlocks.Controls
{
    public sealed partial class RegressionNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;

        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        // Dense 속성
        public string Units => UnitsBox.Text;
        public string DenseActivation => (DenseActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // Activation 속성
        public string Activation => (ActivationOnlyBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        public RegressionNode(string nodeType)
        {
            this.InitializeComponent();

            // nodeType에 따라 패널 자동 표시
            DensePanel.Visibility = nodeType == "Dense" ? Visibility.Visible : Visibility.Collapsed;
            ActivationPanel.Visibility = nodeType == "Activation" ? Visibility.Visible : Visibility.Collapsed;

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };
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
