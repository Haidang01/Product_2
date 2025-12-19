using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class DemoCccd
    {
        public int Id { get; set; }
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string StudentClass { get; set; }
        public string IdentificationCard { get; set; }
        public string SubjectName { get; set; }
        public DateTime? ExamDateTime { get; set; }
        public string ExaminationRoom { get; set; }
        public string UpdateDescription { get; set; }
    }
}
