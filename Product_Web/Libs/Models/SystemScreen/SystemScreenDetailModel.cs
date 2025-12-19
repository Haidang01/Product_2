using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SystemScreen;

public class SystemScreenDetailModel
{
    public string ScreenCode { get; set; }
    public string ScreenName { get; set; }
    public dynamic DataSystemScreen { get; set; }
    public IEnumerable<dynamic> DataSearchArea { get; set; }
    public IEnumerable<dynamic> DataSearchManual { get; set; }
    public IEnumerable<dynamic> DataView { get; set; }
    public IEnumerable<dynamic> DataAddEdit { get; set; }
    public IEnumerable<dynamic> DataUpsertMapping { get; set; }
    public IEnumerable<dynamic> DataUpsertMappingDetail { get; set; }
    public IEnumerable<dynamic> DataUpload { get; set; }
    public IEnumerable<dynamic> DataUploadMapping { get; set; }
    public IEnumerable<dynamic> DataUploadMappingDetail { get; set; }
    public IEnumerable<dynamic> DataDelete { get; set; }
    public IEnumerable<dynamic> DataModal { get; set; }
    public IEnumerable<dynamic> DataModalDetail { get; set; }
    public IEnumerable<dynamic> DataExport { get; set; }
    public IEnumerable<dynamic> DataExportFilter { get; set; }
    public IEnumerable<dynamic> DataExportDetail { get; set; }




    

    
}