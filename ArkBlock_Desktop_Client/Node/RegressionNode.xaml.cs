using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class RegressionNode : UserControl, ICanvasNode
    {
        private bool _isExpanded = false;
        public int Id { get; set; } = 0;
        public List<int> NextNodeIds { get; set; } = new();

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

        // ✅ 기본 생성자
        public RegressionNode()
        {
            this.InitializeComponent();
            SetupNodeBorderEffects();
        }

        // ✅ 타입 지정 생성자
        public RegressionNode(string type) : this()
        {
            InitializeByType(type);
        }

        // ✅ hover 효과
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

            DensePanel.Visibility = type == "Dense" ? Visibility.Visible : Visibility.Collapsed;
            ActivationPanel.Visibility = type == "Activation" ? Visibility.Visible : Visibility.Collapsed;
        }

        // ✅ 설정 버튼 클릭 시 애니메이션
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

        // ✅ 옵션 추출 (Type 키 제거됨)
        public Dictionary<string, object> GetOptions()
        {
            if (DensePanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["units"] = UnitsBox.Text,
                    ["activation"] = DenseActivationBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : ""
                };
            }
            else if (ActivationPanel.Visibility == Visibility.Visible)
            {
                return new Dictionary<string, object>
                {
                    ["activation"] = ActivationOnlyBox.SelectedItem is ComboBoxItem item ? item.Content?.ToString() ?? "" : ""
                };
            }

            return new();
        }

        // ✅ 옵션 복원 (Type 키 사용 안함)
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

            // 이미 노드 타입에 따라 초기화된 상태라고 가정 (InitializeByType은 외부에서 호출됨)
            if (DensePanel.Visibility == Visibility.Visible)
            {
                SetTextBox(UnitsBox, "units");
                SetComboBox(DenseActivationBox, "activation");
            }
            else if (ActivationPanel.Visibility == Visibility.Visible)
            {
                SetComboBox(ActivationOnlyBox, "activation");
            }
        }
    }
}
