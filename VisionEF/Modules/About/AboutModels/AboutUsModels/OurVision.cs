using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.About.AboutModels.AboutUsModels
{
    internal class OurVision
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
