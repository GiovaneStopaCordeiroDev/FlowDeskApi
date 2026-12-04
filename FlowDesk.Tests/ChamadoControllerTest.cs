using FlowDesk_API_.Context;
using FlowDesk_API_.Modelos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using static FlowDesk_API_.Modelos.StatusChamadoEnum;

namespace FlowDesk.Tests
{
    public class ChamadoControllerTest : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;
        public ChamadoControllerTest(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ListarChamados_SemToken_Retorna401()
        {
             using var client = _factory.CreateClient();

             var resposta = await client.GetAsync("/api/v1/chamado/listaChamado");

             Assert.Equal(
             HttpStatusCode.Unauthorized,
             resposta.StatusCode);
        }

        [Fact]
        public async Task RetornaChamadoInexistente_Retorna404()
        {
            var usuarioId = await CriarUsuarioNoBanco("admin-1", "Administrador");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Administrador");

            var idInexistente = Guid.NewGuid();
            var resposta = await client.GetAsync($"/api/v1/chamado/{idInexistente}/listarporid");

            Assert.Equal(
            HttpStatusCode.NotFound,
            resposta.StatusCode);
        }

        [Fact]
        public async Task CriaChamado_Retorna201()
        {
            var usuarioId = await CriarUsuarioNoBanco($"cliente-{Guid.NewGuid()}", "Cliente");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Cliente");


            var resposta = await client.PostAsJsonAsync($"/api/v1/chamado/publicaChamado", new {
                Titulo = "Chamado de Teste",
                Descricao = "Descrição do chamado de teste"
            });

            Assert.Equal(
            HttpStatusCode.Created,
            resposta.StatusCode);
        }

        [Fact]
        public async Task ListarChamados_ComCargoCliente_Retorna403()
        {
            var usuarioId = await CriarUsuarioNoBanco($"cliente-{Guid.NewGuid()}", "Cliente");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Cliente");

            var resposta = await client.GetAsync("/api/v1/chamado/listaChamado");

            Assert.Equal(
            HttpStatusCode.Forbidden,
            resposta.StatusCode);
        }

        [Fact]
        public async Task PublicarChamado_UsuarioSemEmpresa_Retorna403()
        {
            var usuarioId = await CriarUsuarioSemEmpresa($"cliente-{Guid.NewGuid()}", "Cliente");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Cliente");

            var resposta = await client.PostAsJsonAsync("/api/v1/chamado/publicaChamado", new {
                Titulo = "Chamado de Teste",
                Descricao = "Descrição do chamado de teste"
            });

            Assert.Equal(
            HttpStatusCode.Forbidden,
            resposta.StatusCode);
        }

        [Fact]
        public async Task ExcluirChamado_ComCargoCliente_Retorna403()
        {
            using var client = _factory.CriarClienteComCargo("cliente-1", "Cliente");

            var id = Guid.NewGuid();
            var resposta = await client.DeleteAsync($"/api/v1/chamado/{id}/deletarChamado");

            Assert.Equal(
            HttpStatusCode.Forbidden,
            resposta.StatusCode);
        }

        [Fact]
        public async Task ExcluirChamado_Fechado_ComCargoGestor_Retorna204()
        {
            var usuarioId = await CriarUsuarioNoBanco("gestor-1", "Gestor");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Gestor");

            var chamadoId = await CriarChamadoNoBanco(StatusChamado.Fechado);
            var resposta = await client.DeleteAsync($"/api/v1/chamado/{chamadoId}/deletarChamado");

            Assert.Equal(
            HttpStatusCode.NoContent,
            resposta.StatusCode);
        }

        [Fact]
        public async Task ExcluirChamado_Aberto_ComCargoGestor_Retorna403()
        {
            var usuarioId = await CriarUsuarioNoBanco("gestor-1", "Gestor");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Gestor");

            var chamadoId = await CriarChamadoNoBanco(StatusChamado.Aberto);    
            var resposta = await client.DeleteAsync($"/api/v1/chamado/{chamadoId}/deletarChamado");

            Assert.Equal(
            HttpStatusCode.Forbidden,
            resposta.StatusCode);
        }

        [Fact]
        public async Task AtribuirTecnico_ComCargoGestor_Retorna200()
        {
            var usuarioId = await CriarUsuarioNoBanco($"gestor-{Guid.NewGuid()}", "Gestor");
            using var client = _factory.CriarClienteComCargo(usuarioId, "Gestor");

            var tecnicoId = await CriarUsuarioNoBanco($"tecnico-{Guid.NewGuid()}", "Tecnico");
            var chamadoId = await CriarChamadoNoBanco(StatusChamado.Aberto);

            var resposta = await client.PatchAsJsonAsync($"/api/v1/chamado/{chamadoId}/atribuirTecnico", new { TecnicoResponsavelId = tecnicoId });

            Assert.Equal(
            HttpStatusCode.OK,
            resposta.StatusCode);
        }



        private async Task<string> CriarUsuarioNoBanco(string nome, string cargo)
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FlowDeskContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

            var empresa = new Empresa
            {
                Id = Guid.NewGuid(),
                Nome = "Empresa Teste",
            };
            context.Add(empresa);

            var usuario = new Usuario
            {
                Id = Guid.NewGuid().ToString(),
                UserName = nome,
                EmpresaId = empresa.Id,
            };

            await userManager.CreateAsync(usuario, "Senha@123");
            await userManager.AddToRoleAsync(usuario, cargo);

            return usuario.Id;
        }

        private async Task<string> CriarUsuarioSemEmpresa(string nome, string cargo)
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FlowDeskContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

            var empresa = new Empresa
            {
                Id = Guid.NewGuid(),
                Nome = "Empresa Teste",


            };
            context.Add(empresa);

            var usuario = new Usuario
            {
                Id = Guid.NewGuid().ToString(),
                UserName = nome,
            };
            await userManager.CreateAsync(usuario, "Senha@123");
            await userManager.AddToRoleAsync(usuario, cargo);

            return usuario.Id;
        }

        public async Task<Guid> CriarChamadoNoBanco(StatusChamado statusChamado)
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FlowDeskContext>();

            var clienteId = await CriarUsuarioNoBanco($"cliente-{Guid.NewGuid()}", "Cliente");
        Usuario? cliente = await context.Users.FirstOrDefaultAsync(u => u.Id == clienteId);
            Guid idEmpresaCliente = cliente.EmpresaId.Value;

            var chamado = new Chamado
            {
                Id = Guid.NewGuid(),
                Titulo = "Chamado de Teste",
                Descricao = "Descrição do chamado de teste",
                StatusChamado = statusChamado,
                Clienteid = clienteId,
                EmpresaId = idEmpresaCliente
            };

            context.Add(chamado);
            await context.SaveChangesAsync();

            return chamado.Id;
        }
    }
}
