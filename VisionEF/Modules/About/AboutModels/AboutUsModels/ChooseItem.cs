using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.About.AboutModels.AboutUsModels
{
    internal class ChooseItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
