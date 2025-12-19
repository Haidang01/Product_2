using System;
using System.Collections.Generic;

namespace Libs.Models.Commons;

public class PaginatedResult<T>
{
    public List<T> Data { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }

    public PaginatedResult(List<T> data, int totalRecords, int currentPage, int pageSize)
    {
        Data = data;
        TotalRecords = totalRecords;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
    }
}
