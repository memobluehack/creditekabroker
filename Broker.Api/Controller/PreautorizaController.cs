using AutoMapper;
using Broker.BusinessLogic.Interfaces;
using Broker.Models;
using Broker.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Broker.Api.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PreautorizaController : ControllerBase
    {
        private readonly ICuestionarioBusiness _cuestionarioBusiness;
        private readonly IDireccionClienteBusiness _drieccionClienteBusiness;
        private readonly INumeroNipBusiness _numeroNipBusiness;
        //private readonly ICirculoCreditoBusiness _circuloCreditoBusiness;
        private readonly IPreautorizaBusiness _preautorizaBusiness;
        private readonly IMapper _mapper;
        public PreautorizaController(ICuestionarioBusiness cuestionarioBusiness,
                                        IDireccionClienteBusiness direccionClienteBusiness,
                                        INumeroNipBusiness numeroNipBusiness,
                                        //ICirculoCreditoBusiness circuloCreditoBusiness,
                                        IPreautorizaBusiness preautorizaBusiness,
                                        IMapper mapper)
        {
            _cuestionarioBusiness = cuestionarioBusiness;
            _drieccionClienteBusiness = direccionClienteBusiness;
            _numeroNipBusiness = numeroNipBusiness;
            _preautorizaBusiness = preautorizaBusiness;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("agregarcuestionario")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaCuestionarioDto>> PostCuestionario(CuestionarioCompletoDto model)
        {
            try
            {
                if (model.Equals(null)) return BadRequest();
                var cuestionario = _mapper.Map<CuestionarioCompleto>(model);
                if (HttpContext.User.Identity is ClaimsIdentity identity)
                    cuestionario.idCliente = Convert.ToInt32(identity.FindFirst("ClientId").Value);
                var result = await _cuestionarioBusiness.PostCuestionario(cuestionario);
                return _mapper.Map<RespuestaCuestionarioDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("agregardomicilio")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaDomicilioDto>> PostDireccion(DomicilioClienteDto model)
        {
            try
            {
                if (model.Equals(null)) return BadRequest();
                var direccion = _mapper.Map<DomicilioCliente>(model);
                if (HttpContext.User.Identity is ClaimsIdentity identity)
                    direccion.ClienteId = Convert.ToInt32(identity.FindFirst("ClientId").Value);
                var result = await _drieccionClienteBusiness.PostDireccionCliente(direccion);
                return _mapper.Map<RespuestaDomicilioDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("generarnip")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaGenerarNipDto>> PostNumeroNip()
        {
            try
            {
                int clienteId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity identity)
                    clienteId = Convert.ToInt32(identity.FindFirst("ClientId").Value);
                if(clienteId == 0)
                    return BadRequest();
                var result = await _numeroNipBusiness.AddNipByCuestionarioId(clienteId);
                return _mapper.Map<RespuestaGenerarNipDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("validarnip")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaValidaBuroDto>> GetValidaNip(PreautorizaDto model)
        {
            try
            {
                if (model.Equals(null)) return BadRequest();
                if(!ModelState.IsValid) return BadRequest();
                var preautoriza = _mapper.Map<Preautoriza>(model);
                if (HttpContext.User.Identity is ClaimsIdentity identity)
                    preautoriza.ClienteId = Convert.ToInt32(identity.FindFirst("ClientId").Value);
                var result = await _preautorizaBusiness.SaveBuro(preautoriza);
                return _mapper.Map<RespuestaValidaBuroDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpPost("PostReporteBuro")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult<bool>> PostReporteBuro(ReporteBuro model)
        //{
        //    try
        //    {
        //        if (model.Equals(null)) return BadRequest();
        //        var reporteBuro = _mapper.Map<ReporteBuro>(model);
        //        var result = await _circuloCreditoBusiness.GetReporteCC(reporteBuro);
        //        return _mapper.Map<bool>(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
    }
}
