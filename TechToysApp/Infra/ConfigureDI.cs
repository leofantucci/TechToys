using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TechToysApp.Cadastros;
using TechToysApp.Consultas;
using TechToysApp.Models;
using TechToysDomain;
using TechToysRepository;
using TechToysRepository.Base;
using TechToysRepository.Context;
using TechToysService.Base;
using TechToysService.Services;

namespace TechToysApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services;
        public static IServiceProvider ServiceProvider;
        public static void Configure()
        {
            // Precisa ser ligado antes de qualquer uso do Npgsql (o MyDBContext também liga).
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            Services = new ServiceCollection();

            #region Usuário logado (sessão)
            Services.AddSingleton<UsuarioAtualService>();
            #endregion

            #region Banco de Dados Injeção de Dependência
            var strCon = File.ReadAllText("Config/ConfigDB.txt");
            Services.AddDbContext<MyDBContext>((provider, options) => options
                .UseNpgsql(strCon)
                .AddInterceptors(new AuditoriaInterceptor(provider.GetRequiredService<UsuarioAtualService>())));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<Fornecedor>, BaseRepository<Fornecedor>>();
            Services.AddScoped<IBaseRepository<Impressora>, BaseRepository<Impressora>>();
            Services.AddScoped<IBaseRepository<MateriaPrima>, BaseRepository<MateriaPrima>>();
            Services.AddScoped<IBaseRepository<Embalagem>, BaseRepository<Embalagem>>();
            Services.AddScoped<IBaseRepository<Peca>, BaseRepository<Peca>>();
            Services.AddScoped<IBaseRepository<Produto>, BaseRepository<Produto>>();
            Services.AddScoped<IBaseRepository<Venda>, BaseRepository<Venda>>();
            Services.AddScoped<IBaseRepository<Usuario>, BaseRepository<Usuario>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<Fornecedor>, BaseService<Fornecedor>>();
            Services.AddScoped<IBaseService<Impressora>, BaseService<Impressora>>();
            Services.AddScoped<IBaseService<MateriaPrima>, BaseService<MateriaPrima>>();
            Services.AddScoped<IBaseService<Embalagem>, BaseService<Embalagem>>();
            Services.AddScoped<IBaseService<Peca>, BaseService<Peca>>();
            Services.AddScoped<IBaseService<Produto>, BaseService<Produto>>();
            Services.AddScoped<IBaseService<Venda>, BaseService<Venda>>();
            Services.AddScoped<IBaseService<Usuario>, BaseService<Usuario>>();

            // Regras de negócio (estoque, vendas e usuários)
            Services.AddScoped<EstoqueService>();
            Services.AddScoped<VendaService>();
            Services.AddScoped<UsuarioService>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cliente, ClienteViewModel>()
                    .ForMember(dest => dest.TipoCliente, opt => opt.MapFrom(src => src.TipoCliente.ToString()));

                config.CreateMap<Fornecedor, FornecedorViewModel>();

                config.CreateMap<Impressora, ImpressoraViewModel>();

                config.CreateMap<MateriaPrima, MateriaPrimaViewModel>()
                    .ForMember(dest => dest.FornecedorId, opt => opt.MapFrom(src => src.Fornecedor != null ? src.Fornecedor.Id : 0))
                    .ForMember(dest => dest.FornecedorNome, opt => opt.MapFrom(src => src.Fornecedor != null ? src.Fornecedor.Nome : ""))
                    .ForMember(dest => dest.PrecoGrama, opt => opt.MapFrom(src => src.Calcular_Preco_Grama()));

                config.CreateMap<Embalagem, EmbalagemViewModel>()
                    .ForMember(dest => dest.Dimensoes, opt => opt.MapFrom(src => $"{src.largura} x {src.comprimento} x {src.altura}"))
                    .ForMember(dest => dest.FornecedorId, opt => opt.MapFrom(src => src.Fornecedor != null ? src.Fornecedor.Id : 0))
                    .ForMember(dest => dest.FornecedorNome, opt => opt.MapFrom(src => src.Fornecedor != null ? src.Fornecedor.Nome : ""));

                config.CreateMap<Peca, PecaViewModel>()
                    .ForMember(dest => dest.ImpressoraNome, opt => opt.MapFrom(src => src.Impressora != null ? src.Impressora.Nome : ""))
                    .ForMember(dest => dest.MateriasPrimas, opt => opt.MapFrom(src =>
                        string.Join(", ", src.MateriasPrimas.Select(x => x.MateriaPrima.Nome + ": " + x.Peso.ToString("N3") + "g"))))
                    .ForMember(dest => dest.CustoTotal, opt => opt.MapFrom(src => src.Calcular_Custo_Total()));

                config.CreateMap<Produto, ProdutoViewModel>()
                    .ForMember(dest => dest.Composicao, opt => opt.MapFrom(src =>
                        string.Join(", ", src.Composicao.Select(x => x.Quantidade + "x " + x.Peca.Nome))))
                    .ForMember(dest => dest.CustoTotal, opt => opt.MapFrom(src => src.Calcular_Custo_Total()))
                    .ForMember(dest => dest.LucroLiquido, opt => opt.MapFrom(src => src.Lucro_Liquido()));

                config.CreateMap<Venda, VendaViewModel>()
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ForMember(dest => dest.Produtos, opt => opt.MapFrom(src =>
                        string.Join(", ", src.ItensVenda.Select(x => x.Quantidade + "x " + x.Produto.Nome))))
                    .ForMember(dest => dest.Embalagens, opt => opt.MapFrom(src =>
                        string.Join(", ", src.EmbalagensVenda.Select(x => x.Quantidade + "x " + x.Embalagem.Nome))))
                    .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Calcular_Lucro_Bruto()))
                    .ForMember(dest => dest.Custo, opt => opt.MapFrom(src => src.Calcular_Gasto_Total()))
                    .ForMember(dest => dest.LucroLiquido, opt => opt.MapFrom(src => src.Calcular_Lucro_Liquido()));

                config.CreateMap<Usuario, UsuarioViewModel>();

                config.CreateMap<MovimentacaoEstoque, MovimentacaoEstoqueViewModel>();

                config.CreateMap<Auditoria, AuditoriaViewModel>()
                    .ForMember(dest => dest.Campos, opt => opt.MapFrom(src => src.DadosNovos ?? src.DadosAntigos ?? ""));

            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());

            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<FormLogin>();
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroFornecedor>();
            Services.AddTransient<CadastroImpressora>();
            Services.AddTransient<CadastroMateriaPrima>();
            Services.AddTransient<CadastroEmbalagem>();
            Services.AddTransient<CadastroPeca>();
            Services.AddTransient<CadastroProduto>();
            Services.AddTransient<CadastroVenda>();
            Services.AddTransient<CadastroEstoque>();
            Services.AddTransient<CadastroUsuario>();
            Services.AddTransient<ConsultaMovimentacoes>();
            Services.AddTransient<ConsultaAuditoria>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
