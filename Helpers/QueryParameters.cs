using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Helpers
{
    public class QueryParameters
    {
        private const int maxPageSize = 50;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6;

        public string? Search { get; set; } = null;
        public string? SortOrder { get; set; } = null;

        public QueryParameters Validate()
        {
            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1) PageSize = 6;
            if (PageSize > maxPageSize) PageSize = maxPageSize;
            return this;
        }
    }
}