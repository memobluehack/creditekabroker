using AutoMapper;
using Broker.BusinessLogic.Interfaces;
using Broker.Models;
using Broker.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Broker.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrecalificaController : ControllerBase
    {
        private readonly IPrecalificaBusiness _precalificaBusiness;
        private readonly IMapper _mapper;
        public PrecalificaController(IPrecalificaBusiness precalificaBusiness,
                                    IMapper mapper)
        {
            _precalificaBusiness = precalificaBusiness;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("pasouno")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PrecalificaDto>> PostClienteDireccionCuestionarioNip(PrecalificateDto model)
        {
            try
            {
                if (model.Equals(null)) return BadRequest();

                var cuestionario = _mapper.Map<Precalificate>(model);
                var result = await _precalificaBusiness.SavePrequalify(cuestionario);
                return _mapper.Map<PrecalificaDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("pasodos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BuroDto>> GetScore(PrecalificaDto model)
        {
            try
            {
                if (model.Equals(null)) return BadRequest();
                var precalifica = _mapper.Map<Precalifica>(model);
                var result = await _precalificaBusiness.SaveBuro(precalifica);
                return _mapper.Map<BuroDto>(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
