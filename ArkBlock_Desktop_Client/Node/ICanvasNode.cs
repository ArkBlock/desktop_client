using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;

namespace ArkBlocks.Controls
{
    public interface ICanvasNode
    {
        string Title { get; set; }
        Ellipse? TopPortEllipse { get; }
        Ellipse? BottomPortEllipse { get; }

        void RegisterPortEvents(
            PointerEventHandler pressed,
            PointerEventHandler entered,
            PointerEventHandler exited
        );
    }
}
