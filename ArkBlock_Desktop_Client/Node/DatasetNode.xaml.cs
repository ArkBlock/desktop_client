using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public sealed partial class DatasetNode : UserControl, ICanvasNode
    {
        public int Id { get; set; } = 0;
        public List<int> NextNodeIds { get; set; } = new();

        public Ellipse TopPortEllipse => TopPort;
        public Ellipse BottomPortEllipse => BottomPort;

        public string Title
        {
            get => NodeTitle.Text;
            set => NodeTitle.Text = value;
        }

        public DatasetNode()
        {
            this.InitializeComponent();

            NodeBorder.PointerEntered += (s, e) =>
            {
                NodeBorder.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.LightGray);
            };

            NodeBorder.PointerExited += (s, e) =>
            {
                NodeBorder.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SystemControlAcrylicWindowBrush"];
            };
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
            return new Dictionary<string, object>();
        }

        public void SetOptions(Dictionary<string, object> options)
        {
            // DatasetNode는 옵션이 없으므로 아무것도 안 함
        }
    }
}
