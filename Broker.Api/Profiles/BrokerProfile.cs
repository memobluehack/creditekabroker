using AutoMapper;
using Broker.Models;
using Broker.Models.Common;
using Broker.Models.DTOs;
using Broker.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Broker.Api.Profiles
{
    public class BrokerProfile : Profile
    {
        public BrokerProfile()
        {
            CreateMap<CuestionarioCompleto, CuestionarioCompletoDto>()
                //.ForMember(u => u.afiliacion, p => p.MapFrom(m => m.afiliacion))
                //.ForMember(u => u.ahorro_credito, p => p.MapFrom(m => m.ahorro_credito))
                //.ForMember(u => u.banco, p => p.MapFrom(m => m.banco))
                //.ForMember(u => u.beneficio_afiliacion, p => p.MapFrom(m => m.beneficio_afiliacion))
                //.ForMember(u => u.conBuro, p => p.MapFrom(m => m.conBuro))
                //.ForMember(u => u.con_agente, p => p.MapFrom(m => m.con_agente))
                //.ForMember(u => u.con_coacreditado, p => p.MapFrom(m => m.con_coacreditado))
                //.ForMember(u => u.demuestro_ingresos, p => p.MapFrom(m => m.demuestro_ingresos))
                //.ForMember(u => u.demuestro_ingresos_coa, p => p.MapFrom(m => m.demuestro_ingresos_coa))
                //.ForMember(u => u.edad, p => p.MapFrom(m => m.edad))
                //.ForMember(u => u.emailAgent, p => p.MapFrom(m => m.emailAgent))
                //.ForMember(u => u.fechaNacimiento, p => p.MapFrom(m => m.fechaNacimiento))
                //.ForMember(u => u.gn1, p => p.MapFrom(m => m.gn1))
                //.ForMember(u => u.gn1, p => p.MapFrom(m => m.gn1))
                ////.ForMember(u => u.gn2, p => p.MapFrom(m => m.gn2))
                ////.ForMember(u => u.idCliente, p => p.MapFrom(m => m.idCliente))
                //.ForMember(u => u.ingreso_bruto, p => p.MapFrom(m => m.ingreso_bruto))
                //.ForMember(u => u.ingreso_coacreditado, p => p.MapFrom(m => m.ingreso_coacreditado))
                //.ForMember(u => u.mobileAgent, p => p.MapFrom(m => m.mobileAgent))
                //.ForMember(u => u.monto_afiliacion, p => p.MapFrom(m => m.monto_afiliacion))
                //.ForMember(u => u.monto_mens_cred, p => p.MapFrom(m => m.monto_mens_cred))
                //.ForMember(u => u.nameAgent, p => p.MapFrom(m => m.nameAgent))
                //.ForMember(u => u.plazo_credito, p => p.MapFrom(m => m.plazo_credito))
                //.ForMember(u => u.quien, p => p.MapFrom(m => m.quien))
                //.ForMember(u => u.realStateDevelopment, p => p.MapFrom(m => m.realStateDevelopment))
                ////.ForMember(u => u.tile, p => p.MapFrom(m => m.tile))
                //.ForMember(u => u.tipo_persona, p => p.MapFrom(m => m.tipo_persona))
                //.ForMember(u => u.uso_credito, p => p.MapFrom(m => m.uso_credito))
                //.ForMember(u => u.valor_credito, p => p.MapFrom(m => m.valor_credito))
            .ReverseMap();


            //CreateMap<Cuestionario, CuestionarioDto>()
            //    //.ForMember(u => u.Adquisicion, p => p.MapFrom(m => m.ad))
            //    .ForMember(u => u.BrutoMensual, p => p.MapFrom(m => m.ingreso_bruto))
            //    .ForMember(u => u.Edad, p => p.MapFrom(m => m.edad))
            //    .ForMember(u => u.Etapa, p => p.MapFrom(m => m.Etapa))
            //    .ForMember(u => u.Proyecto, p => p.MapFrom(m => m.Proyecto))
            //    .ForMember(u => u.ValorCredito, p => p.MapFrom(m => m.ValorCredito))
            //    .ReverseMap();

            CreateMap<CuestionarioCompleto, CuestionarioDto>()
                .ForMember(u => u.BrutoMensual, p => p.MapFrom(m => m.ingreso_bruto))
                .ForMember(u => u.Edad, p => p.MapFrom(m => m.edad))
                .ForMember(u => u.Etapa, p => p.MapFrom(m => m.Etapa))
                .ForMember(u => u.Proyecto, p => p.MapFrom(m => m.Proyecto))
                .ForMember(u => u.ValorCredito, p => p.MapFrom(m => m.ValorCredito))
                .ReverseMap();

            CreateMap<DomicilioCliente, DomicilioClienteDto>().ReverseMap();
            CreateMap<NumeroNip, NumeroNipDto>().ReverseMap();

            CreateMap<Usuario, UsuarioRegistroPrecalificaDto>()
               .ForMember(u => u.Id, p => p.MapFrom(m => m.id_cliente))
               .ForMember(u => u.Nombres, p => p.MapFrom(m => m.nombre))
               .ForMember(u => u.ApellidoPaterno, p => p.MapFrom(m => m.a_paterno))
               .ForMember(u => u.ApellidoMaterno, p => p.MapFrom(m => m.a_materno))
               .ForMember(u => u.Email, p => p.MapFrom(m => m.mail))
               .ForMember(u => u.Telefono, p => p.MapFrom(m => m.telefono))
               .ForMember(u => u.Rfc, p => p.MapFrom(m => m.rfc))
               .ReverseMap();

            CreateMap<Usuario, UsuarioRegistroDto>()
                //.ForMember(u => u.Id, p => p.MapFrom(m => m.id_cliente))
                .ForMember(u => u.Nombres, p => p.MapFrom(m => m.nombre))
                .ForMember(u => u.ApellidoPaterno, p => p.MapFrom(m => m.a_paterno))
                .ForMember(u => u.ApellidoMaterno, p => p.MapFrom(m => m.a_materno))
                .ForMember(u => u.Password, p => p.MapFrom(m => m.pass))
                .ForMember(u => u.Email, p => p.MapFrom(m => m.mail))
                .ForMember(u => u.Telefono, p => p.MapFrom(m => m.telefono))
                .ReverseMap();

            //CreateMap<Usuario, UsuarioActualizacionDto>()
            //    .ReverseMap();

            CreateMap<Usuario, UsuarioListaDto>()
                .ForMember(u => u.Id, p => p.MapFrom(m => m.id_cliente))
                .ForMember(u => u.Nombres, p => p.MapFrom(m => m.nombre))
                .ForMember(u => u.ApellidoPaterno, p => p.MapFrom(m => m.a_paterno))
                .ForMember(u => u.ApellidoMaterno, p => p.MapFrom(m => m.a_materno))
                .ForMember(u => u.Email, p => p.MapFrom(m => m.mail))
                .ForMember(u => u.Telefono, p => p.MapFrom(m => m.telefono))
                .ReverseMap();

            CreateMap<Usuario, LoginModelDto>()
                .ForMember(u=>u.Email, p=> p.MapFrom(m=>m.mail))
                .ForMember(u => u.Password, p => p.MapFrom(m => m.pass))
                //.ForMember(u => u.Clave, p => p.MapFrom(m => m.clave))
                .ReverseMap();

            CreateMap<Usuario, UsuarioDto>()
                .ForMember(u => u.ClienteId, p => p.MapFrom(m => m.id_cliente))
                .ForMember(u => u.Nombres, p => p.MapFrom(m => m.nombre))
                .ForMember(u => u.ApellidoPaterno, p => p.MapFrom(m => m.a_paterno))
                .ForMember(u => u.ApellidoMaterno, p => p.MapFrom(m => m.a_materno))
                .ForMember(u => u.Telefono, p => p.MapFrom(m => m.telefono))
                .ForMember(u => u.Rfc, p => p.MapFrom(m => m.rfc))
                .ForMember(u => u.Email, p => p.MapFrom(m => m.mail))
                .ForMember(u => u.Username, p => p.MapFrom(m => m.username))
                .ForMember(u => u.Password, p => p.MapFrom(m => m.pass))
                .ReverseMap();

            CreateMap<Precalificate, PrecalificateDto>().ReverseMap();
            CreateMap<Precalifica, PrecalificaDto>().ReverseMap();
            CreateMap<Preautoriza, PreautorizaDto>().ReverseMap();
            CreateMap<Score, ScoreDto>().ReverseMap();
            CreateMap<Bancos, BancosDto>().ReverseMap();
            CreateMap<Instrumento, InstrumentoDto>().ReverseMap();
            CreateMap<RespuestaCuestionario, RespuestaCuestionarioDto>().ReverseMap();
            CreateMap<RespuestaDomicilio, RespuestaDomicilioDto>().ReverseMap();
            CreateMap<RespuestaGenerarNip, RespuestaGenerarNipDto>().ReverseMap();
            CreateMap<RespuestaValidaBuro, RespuestaValidaBuroDto>().ReverseMap();

            CreateMap<Buro, BuroDto>().ReverseMap();
        }
        
    }
}
