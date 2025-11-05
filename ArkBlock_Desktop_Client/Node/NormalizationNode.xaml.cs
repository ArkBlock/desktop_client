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
        private string _nodeType = "";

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
        public NormalizationNode()
        {
            this.InitializeComponent();
            SetupNodeBorderEffects();
        }

        // ✅ 타입 지정 생성자
        public NormalizationNode(string type) : this()
        {
            InitializeByType(type);
        }

        // ✅ hover 효과 통일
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

        // ✅ 타입별 패널 표시
        private void InitializeByType(string type)
        {
            _nodeType = type;
            Title = type;

            DropoutPanel.Visibility = Visibility.Collapsed;
            BatchNormPanel.Visibility = Visibility.Collapsed;

            switch (type)
            {
                case "Dropout":
                    DropoutPanel.Visibility = Visibility.Visible;
                    break;
                case "BatchNormalization":
                    BatchNormPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        // ✅ 옵션 패널 토글 애니메이션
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

        // ✅ 포트 이벤트 등록
        public void RegisterPortEvents(PointerEventHandler pressed, PointerEventHandler entered, PointerEventHandler exited)
        {
            TopPortEllipse.PointerPressed += pressed;
            BottomPortEllipse.PointerPressed += pressed;

            TopPortEllipse.PointerEntered += entered;
            BottomPortEllipse.PointerEntered += entered;

            TopPortEllipse.PointerExited += exited;
            BottomPortEllipse.PointerExited += exited;
        }

        // ✅ 옵션 추출
        public Dictionary<string, object> GetOptions()
        {
            var dict = new Dictionary<string, object>();

            if (_nodeType == "Dropout")
            {
                dict["rate"] = RateBox.Text;
                dict["seed"] = SeedBox.Text;
            }
            else if (_nodeType == "BatchNormalization")
            {
                dict["axis"] = AxisBox.Text;
                dict["momentum"] = MomentumBox.Text;
                dict["epsilon"] = EpsilonBox.Text;
                dict["center"] = CenterBox.IsChecked ?? false;
                dict["scale"] = ScaleBox.IsChecked ?? false;
                dict["betaInitializer"] = BetaInitBox.Text;
                dict["gammaInitializer"] = GammaInitBox.Text;
            }

            return dict;
        }

        // ✅ 옵션 복원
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
                SetTextBox(RateBox, "rate");
                SetTextBox(SeedBox, "seed");
            }
            else if (_nodeType == "BatchNormalization")
            {
                SetTextBox(AxisBox, "axis");
                SetTextBox(MomentumBox, "momentum");
                SetTextBox(EpsilonBox, "epsilon");
                SetCheckBox(CenterBox, "center");
                SetCheckBox(ScaleBox, "scale");
                SetTextBox(BetaInitBox, "betaInitializer");
                SetTextBox(GammaInitBox, "gammaInitializer");
            }
        }
    }
}
