using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
using System.Collections.Generic;

namespace ArkBlocks.Controls
{
    public interface ICanvasNode
    {
        int Id { get; set; }  
        string Title { get; set; }
        Ellipse? TopPortEllipse { get; }
        Ellipse? BottomPortEllipse { get; }

        Dictionary<string, object> GetOptions();
        void SetOptions(Dictionary<string, object> options);

        List<int> NextNodeIds { get; set; }

        void RegisterPortEvents(
            PointerEventHandler pressed,
            PointerEventHandler entered,
            PointerEventHandler exited
        );
    }

}
