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
        public int Id { get; set; }
        public List<int> NextNodeIds { get; set; } = new();
        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        public string NodeType { get; private set; }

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
            NodeType = nodeType;

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };
            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };

            // TypeBox 제거 → nodeType 기반으로 초기 상태 설정
            InitializeByNodeType(nodeType);
        }

        private void InitializeByNodeType(string nodeType)
        {
            LSTMPanel.Visibility = Visibility.Collapsed;
            SimpleRNNPanel.Visibility = Visibility.Collapsed;

            switch (nodeType)
            {
                case "LSTM":
                    LSTMPanel.Visibility = Visibility.Visible;
                    break;
                case "SimpleRNN":
                    SimpleRNNPanel.Visibility = Visibility.Visible;
                    break;
            }
            NodeTitle.Text = nodeType;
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
            if (NodeType == "LSTM")
            {
                return new Dictionary<string, object>
                {
                    ["NodeType"] = NodeType,
                    ["LSTMUnits"] = LSTMUnitsBox.Text,
                    ["LSTMActivation"] = LSTMActivationBox.SelectedItem is ComboBoxItem item1 ? item1.Content?.ToString() ?? "" : "",
                    ["RecurrentActivation"] = RecurrentActivationBox.SelectedItem is ComboBoxItem item2 ? item2.Content?.ToString() ?? "" : ""
                };
            }
            else if (NodeType == "SimpleRNN")
            {
                return new Dictionary<string, object>
                {
                    ["NodeType"] = NodeType,
                    ["RNNUnits"] = RNNUnitsBox.Text,
                    ["RNNActivation"] = RNNActivationBox.SelectedItem is ComboBoxItem item1 ? item1.Content?.ToString() ?? "" : "",
                    ["UseBias"] = UseBiasBox.IsChecked ?? false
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

            if (!options.TryGetValue("NodeType", out var type)) return;
            NodeType = type?.ToString() ?? "LSTM";
            InitializeByNodeType(NodeType);

            if (NodeType == "LSTM")
            {
                SetTextBox(LSTMUnitsBox, "LSTMUnits");
                SetComboBox(LSTMActivationBox, "LSTMActivation");
                SetComboBox(RecurrentActivationBox, "RecurrentActivation");
            }
            else if (NodeType == "SimpleRNN")
            {
                SetTextBox(RNNUnitsBox, "RNNUnits");
                SetComboBox(RNNActivationBox, "RNNActivation");
                UseBiasBox.IsChecked = options.TryGetValue("UseBias", out var ub) && bool.Parse(ub?.ToString() ?? "false");
            }
        }
    }
}
