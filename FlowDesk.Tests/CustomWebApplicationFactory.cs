using FlowDesk_API_.Context;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlowDesk.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {

        // Um banco em memória por factory (fora do lambda, para não criar um banco novo a cada request)
        private readonly string _dbName = $"FlowDeskTestDb_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<FlowDeskContext>>();
                services.RemoveAll(typeof(IDbContextOptionsConfiguration<FlowDeskContext>));
                services.AddDbContext<FlowDeskContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });

                services.AddAuthentication(opts =>
                {

                    opts.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                    opts.DefaultChallengeScheme = TestAuthHandler.Scheme;
                    opts.DefaultScheme = TestAuthHandler.Scheme;

                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.Scheme, _ => { });

            });
        }

        public HttpClient CriarClienteComCargo(string userId, params string[] cargos)
        {

            var client = CreateClient();
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, userId);
            client.DefaultRequestHeaders.Add(TestAuthHandler.RolesHeader, string.Join(',', cargos));

            return client;
        }
    }
}   
