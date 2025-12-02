using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrCodeCleanArchitcture.Application.Common
{
    public class PaginatedResult<T> : Result<IEnumerable<T>>
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }


        public static PaginatedResult<T> Success(
          IEnumerable<T> data,
          int totalCount,
          int pageNumber,
          int pageSize,
          string? message = null)
        {
            return new PaginatedResult<T>
            {
                IsSuccess = true,
                Data = data,
                TotalCount = totalCount,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Message = message ?? "Data retrieved successfully",
                StatusCode = 200
            };
        }

    }
}
