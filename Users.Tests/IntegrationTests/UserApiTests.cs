using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using System.Net.Http.Json;
using Users.API; // Proyecto API
using Users.Tests.WebApplication;
using Xunit;

namespace Users.Tests.IntegrationTests
{
    public class UserApiTests : IClassFixture<CustomWebAplicationFactory>
    {
        private readonly HttpClient _client;

        public UserApiTests(CustomWebAplicationFactory factory)
        {
            _client = factory.CreateClient(); // Levanta la API en memoria
        }

        [Fact]
        public async Task CreateUser_ShouldReturn201Create()
        {
            var newUser = new
            {
                nombre = "Sebastian",
                apellido = "Fuentes",
                cedula = "2434567890",
                email = "sebas2@example.com",
                telefono = "0999999999",
                provincia = "Pichincha",
                dataNascimento = DateTime.UtcNow.AddYears(-25),
                activo = true
            };



            // Act - Usa la ruta completa "/api/users"
            var response = await _client.PostAsJsonAsync("api/v1/User", newUser);


            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            // Verificar que la respuesta incluye la ubicación del recurso
            response.Headers.Location.Should().NotBeNull();

        }
    }
}