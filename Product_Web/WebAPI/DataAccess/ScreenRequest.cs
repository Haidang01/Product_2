using System;
using System.Collections.Generic;
using System.Dynamic;

namespace WebAPI.DataAccess
{
    public class ScreenRequest
    {
        public class GetDataRequest
        {
            public string ScreenCode { get; set; }
            public Dictionary<string, string> DictionaryData { get; set; }
        }

        public class DeleteRequest
        {
            public string ScreenCode { get; set; }
            public List<string> Ids { get; set; }
        }

        public class UpsertRequest
        {
            public string ScreenCode { get; set; }
            public ExpandoObject Data { get; set; }
        }

        public class UploadRequest
        {
            public string ScreenCode { get; set; }
            public string Base64String { get; set; }
        }
    }
}