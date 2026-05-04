using Broker.BusinessLogic.Services;
using Broker.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Broker.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BroadCasterController : ControllerBase
    {
        private readonly BroadCasterMobileServices _broadCaster;

        public BroadCasterController()
        {
            _broadCaster = new BroadCasterMobileServices();
        }
        // GET api/<BroadCasterController>/5
        [HttpGet]
        [Route("getBroadCaster/{to}/{nip}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> GetBroadCaster(string to, int nip)
        {
            try
            {
                return await _broadCaster.SendSmsNip(to, nip, 1);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("postSmsAsociado")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> PostSmsAsociado([FromBody] AsociadoRequest model)
        {
            try
            {
                return await _broadCaster.SendSmsAsociado(model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
