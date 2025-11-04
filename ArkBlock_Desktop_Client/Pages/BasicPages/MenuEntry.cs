using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlocks.View
{
    public class MenuEntry
    {
        public string DisplayName { get; set; } 
        public string Tag { get; set; }
        public IconElement Icon { get; set; }
        public NavigationViewItem NavItem { get; set; }
    }
}
