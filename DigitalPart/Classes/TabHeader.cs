using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalPart.Classes
{
    public class TabHeader
    {
        public string Title { get; set; }
        public string Icon { get; set; }

        public TabHeader(string title, string icon)
        {
            Title = title;
            Icon = icon;
        }

    }
}
