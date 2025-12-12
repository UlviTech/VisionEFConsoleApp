using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.About.AboutModels.GraduatesModels
{
    internal class Graduate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ImagePath { get; set; }
        public string FullName { get; set; }
        public string CertificationLevel { get; set; }
        public string IeltsScore { get; set; }
    }
}
