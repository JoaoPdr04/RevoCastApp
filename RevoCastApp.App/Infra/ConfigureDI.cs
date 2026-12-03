using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RevoCastApp.App;
using RevoCastApp.App.Cadastros;
using RevoCastApp.Domain.Entities;
using RevoCastApp.App.Models;
using RevoCastApp.Repository.Base;
using RevoCastApp.Repository.Context;
using RevoCastApp.Service.Base;
using Microsoft.Extensions.Logging.Abstractions;

namespace RevoCastApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services = new ServiceCollection();
        public static ServiceProvider? ServicesProvider;

        public static void ConfigureServices()
        {
            Services.AddDbContext<MyDBContext>(options =>
            {
                options.UseNpgsql("Host=localhost;Port=5432;Database=RevoCastDB;Username=postgres;Password=ifsp");
            });

            Services.AddScoped<IBaseRepository<Membro>, BaseRepository<Membro>>();
            Services.AddScoped<IBaseRepository<Convidado>, BaseRepository<Convidado>>();
            Services.AddScoped<IBaseRepository<EtapaProducao>, BaseRepository<EtapaProducao>>();
            Services.AddScoped<IBaseRepository<Episodio>, BaseRepository<Episodio>>();
            Services.AddScoped<IBaseRepository<EquipeEpisodio>, BaseRepository<EquipeEpisodio>>();
            Services.AddScoped<IBaseRepository<ParticipacaoConvidado>, BaseRepository<ParticipacaoConvidado>>();
            Services.AddScoped<IBaseRepository<Corte>, BaseRepository<Corte>>();
            Services.AddScoped<IBaseRepository<Tarefa>, BaseRepository<Tarefa>>();

            Services.AddScoped<IBaseService<Membro>, BaseService<Membro>>();
            Services.AddScoped<IBaseService<Convidado>, BaseService<Convidado>>();
            Services.AddScoped<IBaseService<EtapaProducao>, BaseService<EtapaProducao>>();
            Services.AddScoped<IBaseService<Episodio>, BaseService<Episodio>>();
            Services.AddScoped<IBaseService<EquipeEpisodio>, BaseService<EquipeEpisodio>>();
            Services.AddScoped<IBaseService<ParticipacaoConvidado>, BaseService<ParticipacaoConvidado>>();
            Services.AddScoped<IBaseService<Corte>, BaseService<Corte>>();
            Services.AddScoped<IBaseService<Tarefa>, BaseService<Tarefa>>();

            Services.AddTransient<CadastroMembro>();
            Services.AddTransient<CadastroConvidado>();
            Services.AddTransient<CadastroEtapaProducao>();
            Services.AddTransient<CadastroEpisodio>();
            Services.AddTransient<CadastroCorte>();
            Services.AddTransient<CadastroTarefa>();

            Services.AddSingleton(new MapperConfiguration(config =>
            {
                config.CreateMap<Membro, MembroViewModel>().ReverseMap();
                config.CreateMap<Convidado, ConvidadoViewModel>().ReverseMap();
                config.CreateMap<EtapaProducao, EtapaProducaoViewModel>().ReverseMap();
                config.CreateMap<Episodio, EpisodioViewModel>()
                    .ForMember(dest => dest.Equipe, opt => opt.MapFrom(src =>
                        src.EquipeEpisodios != null && src.EquipeEpisodios.Any()
                            ? string.Join("\n", src.EquipeEpisodios.Select(ee => $"• {ee.membro.nome} ({ee.funcao})"))
                            : "Nenhum"))
                    .ForMember(dest => dest.Convidados, opt => opt.MapFrom(src =>
                        src.Participacoes != null && src.Participacoes.Any()
                            ? string.Join("\n", src.Participacoes.Select(p => $"• {p.convidado.nome} ({p.status})"))
                            : "Nenhum"));
                config.CreateMap<EquipeEpisodio, EquipeEpisodioViewModel>()
                    .ForMember(dest => dest.MembroId, opt => opt.MapFrom(src => src.membro.Id))
                    .ForMember(dest => dest.NomeMembro, opt => opt.MapFrom(src => src.membro.nome));

                config.CreateMap<ParticipacaoConvidado, ParticipacaoConvidadoViewModel>()
                    .ForMember(dest => dest.ConvidadoId, opt => opt.MapFrom(src => src.convidado.Id))
                    .ForMember(dest => dest.NomeConvidado, opt => opt.MapFrom(src => src.convidado.nome));

                config.CreateMap<Corte, CorteViewModel>()
                    .ForMember(dest => dest.EpisodioId, opt => opt.MapFrom(src => src.episodio.Id))
                    .ForMember(dest => dest.Episodio, opt => opt.MapFrom(src => $"Ep. {src.episodio.numero_ep} - {src.episodio.titulo}"))
                    .ForMember(dest => dest.MembroId, opt => opt.MapFrom(src => src.membro.Id))
                    .ForMember(dest => dest.Membro, opt => opt.MapFrom(src => src.membro.nome));

                config.CreateMap<Tarefa, TarefaViewModel>()
                    .ForMember(dest => dest.EpisodioId, opt => opt.MapFrom(src => src.episodio.Id))
                    .ForMember(dest => dest.Episodio, opt => opt.MapFrom(src => $"Ep. {src.episodio.numero_ep} - {src.episodio.titulo}"))
                    .ForMember(dest => dest.EtapaId, opt => opt.MapFrom(src => src.etapa.Id))
                    .ForMember(dest => dest.Etapa, opt => opt.MapFrom(src => src.etapa)) 
                    .ForMember(dest => dest.MembroId, opt => opt.MapFrom(src => src.membro.Id))
                    .ForMember(dest => dest.Membro, opt => opt.MapFrom(src => src.membro.nome));

            }, NullLoggerFactory.Instance).CreateMapper());

            ServicesProvider = Services.BuildServiceProvider();
        }
    }
}