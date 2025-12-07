using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Helpers
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            if (exception.Message.Contains("Violation of UNIQUE KEY constraint"))
            {
                string message = string.Empty;
                string filed = AddOnErrorMessages.ExtractUniqueConstraintNames(exception.Message)[0];
                if (filed.Contains("UQ__"))
                {
                    message = CheckDuplicateType(exception.Message);
                }
                else
                {
                    message = filed + " Alredy exists in the database, please provide new " + filed;
                }


                var response = new
                {
                    message = message,
                    detail = exception.Message // optionally return more details about the exception
                };

                var jsonResponse = JsonSerializer.Serialize(response);
                return context.Response.WriteAsync(jsonResponse);

            }
            else if (exception.Message.Contains("Cannot insert duplicate key in object"))
            {

                string message = CheckDuplicateType(exception.Message);
                var response = new
                {
                    message = message,
                    detail = exception.Message // optionally return more details about the exception
                };

                var jsonResponse = JsonSerializer.Serialize(response);
                return context.Response.WriteAsync(jsonResponse);

            }


            else
            {
                var response = new
                {
                    message = "Internal Server Error",
                    detail = exception.Message // optionally return more details about the exception
                };

                var jsonResponse = JsonSerializer.Serialize(response);
                return context.Response.WriteAsync(jsonResponse);
            }




        }

        public string CheckDuplicateType(string exceptionString)
        {
            string emailPattern = @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}";
            string mobilePattern = @"\b\d{10}\b";
            string keyValuePattern = @"\(([^)]+)\)";

            var emailMatch = Regex.Match(exceptionString, emailPattern);
            var mobileMatch = Regex.Match(exceptionString, mobilePattern);
            var keyValueMatch = Regex.Match(exceptionString, keyValuePattern);
            if (emailMatch.Success)
            {
                return "Email Alredy exists in the database : " + emailMatch.Value;
            }
            else if (mobileMatch.Success)
            {
                return "Mobile Number Alredy exists in the database: " + mobileMatch.Value;
            }
            else if (keyValueMatch.Success)
            {
                return "The duplicate key value is: " + keyValueMatch.Groups[1].Value;
            }
            else
            {
                return "No valid Email or Mobile Number found.";
            }
        }
    }

    public static class AddOnErrorMessages
    {

        public static List<string> ExtractUniqueConstraintNames(string input)
        {
            var constraints = new List<string>();

            // Regular expression to match the constraint name
            string pattern = @"Violation of UNIQUE KEY constraint '([^']+)'";
            var matches = Regex.Matches(input, pattern);

            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    // Add the captured group into the list
                    constraints.Add(match.Groups[1].Value);
                }
            }

            return constraints;
        }
    }
}
