using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace Net.Practicas.Usuarios.Api.Midlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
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

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string message = "Ocurrió un error interno.";
            HttpStatusCode status;


            var exceptionType = exception.GetType();
            if (exceptionType == typeof(NombreNotUniqueException))
            {
                status = HttpStatusCode.InternalServerError; // 404
                message = exception.Message;
            }
            else
            {
                status = HttpStatusCode.InternalServerError; // 500 para excepciones no manejadas
                                                             // Considera loggear la excepción completa aquí
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)status;

            var responseModel = new ResponseModelDto(message);
            return context.Response.WriteAsync(JsonSerializer.Serialize(responseModel));

            //HttpStatusCode status;
            //string message = "Ocurrió un error interno.";
            //var stackTrace = string.Empty;

            //// Mapeo de tipos de excepción a códigos de estado HTTP específicos
            //var exceptionType = exception.GetType();
            //if (exceptionType == typeof(RecursoNoEncontradoException))
            //{
            //    status = HttpStatusCode.NotFound; // 404
            //    message = exception.Message;
            //}
            //else if (exceptionType == typeof(ValidacionException))
            //{
            //    status = HttpStatusCode.BadRequest; // 400
            //    message = exception.Message;
            //}
            //else if (exceptionType == typeof(ConflictoException))
            //{
            //    status = HttpStatusCode.Conflict; // 409
            //    message = exception.Message;
            //}
            //else
            //{
            //    status = HttpStatusCode.InternalServerError; // 500 para excepciones no manejadas
            //                                                 // Considera loggear la excepción completa aquí
            //}

            //context.Response.ContentType = "application/json";
            //context.Response.StatusCode = (int)status;

            //// Formato de respuesta JSON estándar
            //var result = System.Text.Json.JsonSerializer.Serialize(new
            //{
            //    statusCode = (int)status,
            //    message = message,
            //    // Incluir stackTrace solo en entorno de desarrollo por seguridad
            //    stackTrace = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development" ? exception.StackTrace : null
            //});

            //return context.Response.WriteAsync(result);
        }
    }
}
