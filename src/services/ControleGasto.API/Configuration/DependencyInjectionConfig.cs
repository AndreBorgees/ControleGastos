using ControleGasto.Application.Commands.Categorias.Atualizar;
using ControleGasto.Application.Commands.Categorias.Excluir;
using ControleGasto.Application.Commands.Categorias.Inserir;
using ControleGasto.Application.Commands.Gastos.Atualizar;
using ControleGasto.Application.Commands.Gastos.Excluir;
using ControleGasto.Application.Commands.Gastos.Inserir;
using ControleGasto.Application.Commands.Receitas.Atualizar;
using ControleGasto.Application.Commands.Receitas.Excluir;
using ControleGasto.Application.Commands.Receitas.Inserir;
using ControleGasto.Application.Commands.Tags.Atualizar;
using ControleGasto.Application.Commands.Tags.Excluir;
using ControleGasto.Application.Commands.Tags.Inserir;
using ControleGasto.Application.Queries.Categorias;
using ControleGasto.Application.Queries.Gastos;
using ControleGasto.Application.Queries.Receitas;
using ControleGasto.Application.Queries.Tags;
using ControleGasto.Domain.Entities.Categorias;
using ControleGasto.Domain.Entities.Gastos;
using ControleGasto.Domain.Entities.Receitas;
using ControleGasto.Domain.Entities.Tags;
using ControleGasto.Infrastructure.Data.Repositories;
using Core.Mediator;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.API.Configuration
{
    public static class DependencyInjectionConfig
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            // Commands
            services.AddScoped<IRequestHandler<InserirGastoCommand, ValidationResult>, InserirGastoCommandHandler>();
            services.AddScoped<IRequestHandler<InserirCategoriaCommand, ValidationResult>, InserirCategoriaCommandHandler>();
            services.AddScoped<IRequestHandler<InserirTagCommand, ValidationResult>, InserirTagCommandHandler>();
            services.AddScoped<IRequestHandler<InserirReceitaCommand, ValidationResult>, InserirReceitaCommandHandler>();
            services.AddScoped<IRequestHandler<AtualizarCategoriaCommand, ValidationResult>, AtualizarCategoriaCommandHandler>();
            services.AddScoped<IRequestHandler<AtualizarGastoCommand, ValidationResult>, AtualizarGastoCommandHandler>();
            services.AddScoped<IRequestHandler<AtualizarTagCommand, ValidationResult>, AtualizarTagCommandHandler>();
            services.AddScoped<IRequestHandler<AtualizarReceitaCommand, ValidationResult>, AtualizarReceitaCommandHandler>();
            services.AddScoped<IRequestHandler<DeletarCategoriaCommand, ValidationResult>, DeletarCategoriaCommandHandler>();
            services.AddScoped<IRequestHandler<DeletarGastoCommand, ValidationResult>, DeletarGastoCommandHandler>();
            services.AddScoped<IRequestHandler<DeletarTagCommand, ValidationResult>, DeletarTagCommandHandler>();
            services.AddScoped<IRequestHandler<DeletarReceitaCommand, ValidationResult>, DeletarReceitaCommandHandler>();

            // Application
            services.AddScoped<IMediatorHandler, MediatorHandler>();

            // Data
            services.AddScoped<IGastoRepository, GastoRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IReceitaRepository, ReceitaRepository>();

            // Queries
            services.AddScoped<ICategoriaQueries, CategoriaQueries>();
            services.AddScoped<IGastoQueries, GastoQueries>();
            services.AddScoped<ITagQueries, TagQueries>();
            services.AddScoped<IReceitaQueries, ReceitaQueries>();
        }
    }
}
