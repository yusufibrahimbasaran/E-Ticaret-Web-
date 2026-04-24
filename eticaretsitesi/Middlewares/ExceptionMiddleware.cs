using eticaretsitesi.Infrastructure.Exceptions;
using eticaretsitesi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace eticaretsitesi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Bir hata oluştu: {ex.Message}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "Sunucu tarafında bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.";

            // Özel hata tiplerine göre status code ve mesaj belirle
            if (exception is NotFoundException)
            {
                statusCode = (int)HttpStatusCode.NotFound;
                message = exception.Message;
            }
            else if (exception is BusinessException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                message = exception.Message;
            }

            context.Response.StatusCode = statusCode;

            // İstek AJAX mı yoksa normal sayfa isteği mi kontrol et
            bool isAjaxRequest = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                                context.Request.Headers["Accept"].ToString().Contains("application/json");

            if (isAjaxRequest)
            {
                // AJAX isteği ise JSON dön
                var errorDetails = new ErrorDetails
                {
                    StatusCode = statusCode,
                    Message = message,
                    DetailedMessage = _env.IsDevelopment() ? exception.ToString() : null
                };

                await context.Response.WriteAsync(errorDetails.ToString());
            }
            else
            {
                if (_env.IsDevelopment())
                {
                    // Geliştirme modunda hatayı gizlemeyelim, doğrudan görelim
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    await context.Response.WriteAsync($"Hata Detayı:\n{exception}");
                    return;
                }

                // Normal sayfa isteği ise MVC Error sayfasına yönlendir
                context.Response.ContentType = "text/html";
                context.Response.Redirect("/Home/Error");
            }
        }
    }
}
