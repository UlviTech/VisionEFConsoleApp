using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.About.AboutModels.VacanciesModels
{
    internal class Vacancie
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
