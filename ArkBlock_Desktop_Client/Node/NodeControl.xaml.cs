using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlock.Controls
{
    public sealed partial class NodeControl : UserControl, ICanvasNode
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

        // ✅ 기본 생성자
        public NodeControl()
        {
            this.InitializeComponent();
            SetupNodeBorderEffects();
        }

        public NodeControl(string nodeType) : this()
        {
            _nodeType = nodeType;
            Title = nodeType;
            InitializeByNodeType(nodeType);
            SetNodeType(nodeType);
        }

        public void SetNodeType(string nodeType)
        {
            var styleKey = nodeType switch
            {
                "Dense" => "DenseNodeStyle",
                "Conv2D" or "Conv1D" or "Conv3D" or "SeparableConv1D" or "SeparableConv2D" => "ConvNodeStyle",
                "LSTM" or "SimpleRNN" or "GRU" => "LSTMNodeStyle",
                "MaxPooling1D" or "MaxPooling2D" or "MaxPooling3D" or
                "AveragePooling1D" or "AveragePooling2D" or "AveragePooling3D" or
                "GlobalMaxPooling2D" or "GlobalAveragePooling2D" => "PoolingNodeStyle",
                "Dropout" => "DropoutNodeStyle",
                "BatchNormalization" => "BatchNormNodeStyle",
                "Flatten" or "Reshape" or "ZeroPadding1D" or "ZeroPadding2D" or "ZeroPadding3D" or
                "UpSampling1D" or "UpSampling2D" or "UpSampling3D" => "TransformNodeStyle",
                _ => "NodeBaseStyle"
            };

            if (Application.Current.Resources.TryGetValue(styleKey, out var style) && style is Style s)
            {
                NodeBorder.Style = s;
            }
        }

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

        private void InitializeByNodeType(string type)
        {
            // 모든 패널 숨김
            HideAllPanels();

            // Dataset 노드는 옵션 패널이 없음
            if (type == "Dataset")
            {
                SettingsButton.Visibility = Visibility.Collapsed;
                return;
            }

            // 타입별 패널 표시
            switch (type)
            {
                // Convolution 계열
                case "Conv1D":
                case "Conv2D":
                case "Conv3D":
                    ConvPanel.Visibility = Visibility.Visible;
                    break;

                case "SeparableConv1D":
                case "SeparableConv2D":
                    SeparableConvPanel.Visibility = Visibility.Visible;
                    break;

                // Pooling 계열
                case "MaxPooling1D":
                case "MaxPooling2D":
                case "MaxPooling3D":
                case "AveragePooling1D":
                case "AveragePooling2D":
                case "AveragePooling3D":
                    PoolingPanel.Visibility = Visibility.Visible;
                    break;

                // Recurrent 계열
                case "LSTM":
                    LSTMPanel.Visibility = Visibility.Visible;
                    break;

                case "SimpleRNN":
                    SimpleRNNPanel.Visibility = Visibility.Visible;
                    break;

                // Normalization 계열
                case "Dropout":
                    DropoutPanel.Visibility = Visibility.Visible;
                    break;

                case "BatchNormalization":
                    BatchNormPanel.Visibility = Visibility.Visible;
                    break;

                // Regression/Dense 계열
                case "Dense":
                    DensePanel.Visibility = Visibility.Visible;
                    break;

                case "Activation":
                    ActivationPanel.Visibility = Visibility.Visible;
                    break;

                // Transformation 계열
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

                case "Flatten":
                    // Flatten은 옵션이 없으므로 설정 버튼만 숨김
                    SettingsButton.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void HideAllPanels()
        {
            // Convolution
            ConvPanel.Visibility = Visibility.Collapsed;
            SeparableConvPanel.Visibility = Visibility.Collapsed;

            // Pooling
            PoolingPanel.Visibility = Visibility.Collapsed;

            // Recurrent
            LSTMPanel.Visibility = Visibility.Collapsed;
            SimpleRNNPanel.Visibility = Visibility.Collapsed;

            // Normalization
            DropoutPanel.Visibility = Visibility.Collapsed;
            BatchNormPanel.Visibility = Visibility.Collapsed;

            // Dense/Activation
            DensePanel.Visibility = Visibility.Collapsed;
            ActivationPanel.Visibility = Visibility.Collapsed;

            // Transformation
            ReshapePanel.Visibility = Visibility.Collapsed;
            ZeroPaddingPanel.Visibility = Visibility.Collapsed;
            UpSampling1DPanel.Visibility = Visibility.Collapsed;
            UpSampling2DPanel.Visibility = Visibility.Collapsed;
            UpSampling3DPanel.Visibility = Visibility.Collapsed;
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

            // Convolution
            if (ConvPanel.Visibility == Visibility.Visible)
            {
                dict["filters"] = FiltersBox.Text;
                dict["kernelsize"] = KernelBox.Text;
                dict["strides"] = StridesBox.Text;
                dict["padding"] = (PaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["activation"] = (ActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (SeparableConvPanel.Visibility == Visibility.Visible)
            {
                dict["filters"] = SepFiltersBox.Text;
                dict["kernelsize"] = SepKernelBox.Text;
                dict["strides"] = SepStridesBox.Text;
                dict["padding"] = (SepPaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["depthmultiplier"] = DepthMultiplierBox.Text;
                dict["activation"] = (SepActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            // Pooling
            else if (PoolingPanel.Visibility == Visibility.Visible)
            {
                dict["poolsize"] = PoolSizeBox.Text;
                dict["strides"] = PoolStridesBox.Text;
                dict["padding"] = (PoolPaddingBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            // Recurrent
            else if (LSTMPanel.Visibility == Visibility.Visible)
            {
                dict["units"] = LSTMUnitsBox.Text;
                dict["activation"] = (LSTMActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["recurrentactivation"] = (RecurrentActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (SimpleRNNPanel.Visibility == Visibility.Visible)
            {
                dict["units"] = RNNUnitsBox.Text;
                dict["activation"] = (RNNActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["usebias"] = UseBiasBox.IsChecked ?? false;
            }
            // Normalization
            else if (DropoutPanel.Visibility == Visibility.Visible)
            {
                dict["rate"] = RateBox.Text;
                dict["seed"] = SeedBox.Text;
            }
            else if (BatchNormPanel.Visibility == Visibility.Visible)
            {
                dict["axis"] = AxisBox.Text;
                dict["momentum"] = MomentumBox.Text;
                dict["epsilon"] = EpsilonBox.Text;
                dict["center"] = CenterBox.IsChecked ?? false;
                dict["scale"] = ScaleBox.IsChecked ?? false;
                dict["betaInitializer"] = BetaInitBox.Text;
                dict["gammaInitializer"] = GammaInitBox.Text;
            }
            // Dense/Activation
            else if (DensePanel.Visibility == Visibility.Visible)
            {
                dict["units"] = UnitsBox.Text;
                dict["activation"] = (DenseActivationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (ActivationPanel.Visibility == Visibility.Visible)
            {
                dict["activation"] = (ActivationOnlyBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            // Transformation
            else if (ReshapePanel.Visibility == Visibility.Visible)
            {
                dict["targetshape"] = TargetShapeBox.Text;
            }
            else if (ZeroPaddingPanel.Visibility == Visibility.Visible)
            {
                dict["padding"] = ZeroPaddingBox.Text;
                dict["dataformat"] = (ZeroPaddingDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (UpSampling1DPanel.Visibility == Visibility.Visible)
            {
                dict["size"] = UpSampling1DSizeBox.Text;
            }
            else if (UpSampling2DPanel.Visibility == Visibility.Visible)
            {
                dict["size"] = UpSampling2DSizeBox.Text;
                dict["dataformat"] = (UpSampling2DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                dict["interpolation"] = (UpSampling2DInterpolationBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            }
            else if (UpSampling3DPanel.Visibility == Visibility.Visible)
            {
                dict["size"] = UpSampling3DSizeBox.Text;
                dict["dataformat"] = (UpSampling3DDataFormatBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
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

            void SetCheckBox(CheckBox box, string key)
            {
                if (options.TryGetValue(key, out var val))
                    box.IsChecked = val is bool b ? b : bool.TryParse(val?.ToString(), out var parsed) && parsed;
            }

            // Convolution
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
            // Pooling
            else if (PoolingPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(PoolSizeBox, "poolsize");
                SetTextBox(PoolStridesBox, "strides");
                SetComboBox(PoolPaddingBox, "padding");
            }
            // Recurrent
            else if (LSTMPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(LSTMUnitsBox, "units");
                SetComboBox(LSTMActivationBox, "activation");
                SetComboBox(RecurrentActivationBox, "recurrentactivation");
            }
            else if (SimpleRNNPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(RNNUnitsBox, "units");
                SetComboBox(RNNActivationBox, "activation");
                SetCheckBox(UseBiasBox, "usebias");
            }
            // Normalization
            else if (DropoutPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(RateBox, "rate");
                SetTextBox(SeedBox, "seed");
            }
            else if (BatchNormPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(AxisBox, "axis");
                SetTextBox(MomentumBox, "momentum");
                SetTextBox(EpsilonBox, "epsilon");
                SetCheckBox(CenterBox, "center");
                SetCheckBox(ScaleBox, "scale");
                SetTextBox(BetaInitBox, "betaInitializer");
                SetTextBox(GammaInitBox, "gammaInitializer");
            }
            // Dense/Activation
            else if (DensePanel.Visibility == Visibility.Visible)
            {
                SetTextBox(UnitsBox, "units");
                SetComboBox(DenseActivationBox, "activation");
            }
            else if (ActivationPanel.Visibility == Visibility.Visible)
            {
                SetComboBox(ActivationOnlyBox, "activation");
            }
            // Transformation
            else if (ReshapePanel.Visibility == Visibility.Visible)
            {
                SetTextBox(TargetShapeBox, "targetshape");
            }
            else if (ZeroPaddingPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(ZeroPaddingBox, "padding");
                SetComboBox(ZeroPaddingDataFormatBox, "dataformat");
            }
            else if (UpSampling1DPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(UpSampling1DSizeBox, "size");
            }
            else if (UpSampling2DPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(UpSampling2DSizeBox, "size");
                SetComboBox(UpSampling2DDataFormatBox, "dataformat");
                SetComboBox(UpSampling2DInterpolationBox, "interpolation");
            }
            else if (UpSampling3DPanel.Visibility == Visibility.Visible)
            {
                SetTextBox(UpSampling3DSizeBox, "size");
                SetComboBox(UpSampling3DDataFormatBox, "dataformat");
            }
        }
    }
}