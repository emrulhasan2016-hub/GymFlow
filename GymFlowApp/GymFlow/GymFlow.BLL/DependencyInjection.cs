using GymFlow.BLL.Mapper;
using GymFlow.BLL.Services;
using GymFlow.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace GymFlow.BLL
{
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public AppException(int statusCode, string message) : base(message) => StatusCode = statusCode;
    }

    public record JwtSettings(string Key, string Issuer, string Audience);

    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString, JwtSettings jwt)
        {
            services.AddDataAccess(connectionString);
            services.AddSingleton(jwt);
            services.AddAutoMapper(typeof(MappingProfile));
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IPaymentService, PaymentService>();
            return services;
        }
    }
}
