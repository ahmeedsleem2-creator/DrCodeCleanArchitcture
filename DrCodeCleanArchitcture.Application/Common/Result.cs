using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrCodeCleanArchitcture.Application.Common
{
    public class Result<TEntity>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public int StatusCode { get; set; }
        public TEntity? Data { get; set; }

        public static Result<TEntity> Success(TEntity data, int statusCode = 200, string? message = null)
        {
            return new Result<TEntity> { Data = data, StatusCode = statusCode, Message = message, IsSuccess = true };
        }

        public static Result<TEntity> Failure(string message, int statusCode = 400)
        {
            return new Result<TEntity> { IsSuccess = false, Message = message };
        }

        public static Result<TEntity> Error(string message , int statusCode = 500)
        {
            return new Result<TEntity> {IsSuccess = false, Message = message , StatusCode = statusCode };
        }
    }
}
