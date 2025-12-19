using System;

namespace Libs.Models.DemoCccd;

public class DemoCccdModel
{
    public int Id { get; set; }
    
    public string StudentCode { get; set; }
    public string StudentName  { get; set; }
    
    public string StudentClass { get; set; }
    
    public string IdentificationCard { get; set; }
    
    public string SubjectName { get; set; }
    public string ExaminationRoom { get; set; }
    
    public DateTime? ExamDateTime { get; set; }
}