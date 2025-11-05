using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class RecurrentNode : UserControl, ICanvasNode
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

        // LSTM
        public string LSTMUnits => LSTMUnitsBox.Text;
        public string LSTMActivation => (LSTMActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public string RecurrentActivation => (RecurrentActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // SimpleRNN
        public string RNNUnits => RNNUnitsBox.Text;
        public string RNNActivation => (RNNActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        public bool UseBias => UseBiasBox.IsChecked ?? false;

        public RecurrentNode(string nodeType)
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

            InitializeByNodeType();
        }

        private void InitializeByNodeType()
        {
            LSTMPanel.Visibility = Visibility.Collapsed;
            SimpleRNNPanel.Visibility = Visibility.Collapsed;

            switch (_nodeType)
            {
                case "LSTM":
                    LSTMPanel.Visibility = Visibility.Visible;
                    break;
                case "SimpleRNN":
                    SimpleRNNPanel.Visibility = Visibility.Visible;
                    break;
            }

            NodeTitle.Text = _nodeType;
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

            if (_nodeType == "LSTM")
            {
                dict["units"] = LSTMUnitsBox.Text;
                dict["activation"] = (LSTMActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["recurrentactivation"] = (RecurrentActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (_nodeType == "SimpleRNN")
            {
                dict["units"] = RNNUnitsBox.Text;
                dict["activation"] = (RNNActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["usebias"] = UseBiasBox.IsChecked ?? false;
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

            InitializeByNodeType();

            if (_nodeType == "LSTM")
            {
                SetTextBox(LSTMUnitsBox, "units");
                SetComboBox(LSTMActivationBox, "activation");
                SetComboBox(RecurrentActivationBox, "recurrentactivation");
            }
            else if (_nodeType == "SimpleRNN")
            {
                SetTextBox(RNNUnitsBox, "units");
                SetComboBox(RNNActivationBox, "activation");
                if (options.TryGetValue("usebias", out var ub))
                    UseBiasBox.IsChecked = ub is bool b ? b : bool.TryParse(ub?.ToString(), out var parsed) && parsed;
            }
        }
    }
}
