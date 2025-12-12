using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Registration.RegistrationEnums;

namespace VisionEF.Modules.Registration.RegistrationModels
{
    internal class Registrant
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string ServiceInterested { get; set; }
        public string LanguageLevel { get; set; }
        public string TimeRange { get; set; }
        public LessonMode LessonMode { get; set; }
        public LessonType LessonType { get; set; }
    }
}
