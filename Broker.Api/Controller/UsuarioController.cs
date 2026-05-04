using AutoMapper;
using Broker.BusinessLogic.Interfaces;
using Broker.Models;
using Broker.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Broker.Api.Controller
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioBusiness _usuarioBusiness;
        private readonly IMapper _mapper;

        public UsuarioController(IUsuarioBusiness usuarioBusiness, IMapper mapper)
        {
            _usuarioBusiness = usuarioBusiness;
            _mapper = mapper;
        }


        // GET: api/usuarios/5
        //[HttpGet("{id}")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<UsuarioListaDto>> Get(int id)
        //{
        //    var usuario = await _usuarioBusiness.ObtenerAsync(id);
        //    if (usuario == null)
        //    {
        //        return NotFound();
        //    }
        //    return _mapper.Map<UsuarioListaDto>(usuario);
        //}

        // POST: api/usuario
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UsuarioListaDto>> Post(UsuarioRegistroDto usuarioDto)
        {
            try
            {
                var usuario = _mapper.Map<Usuario>(usuarioDto);

                var nuevoUsuario = await _usuarioBusiness.Agregar(usuario);
                if (nuevoUsuario == null)
                {
                    return BadRequest();
                }

                var nuevoUsuarioDto = _mapper.Map<UsuarioListaDto>(nuevoUsuario);
                return CreatedAtAction(nameof(Post), new { id = nuevoUsuarioDto.Id }, nuevoUsuarioDto);

            }
            catch (Exception ex)
            {
                return Problem(ex.Message, statusCode: (int)HttpStatusCode.BadRequest);
            }
        }

        // POST: api/usuario/cambiarcontrasena
        [HttpPut]
        [Route("cambiarcontrasena")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PutCambiarContrasena(LoginModelDto usuarioContrasenaDto)
        {
            try
            {
                var usuario = _mapper.Map<Usuario>(usuarioContrasenaDto);
                var resultado = await _usuarioBusiness.CambiarContrasena(usuario);
                if (!resultado)
                {
                    return BadRequest();
                }
                return NoContent();

            }
            catch (Exception ex)
            {
                return Problem(ex.Message, statusCode: (int)HttpStatusCode.BadRequest);
            }
        }

        // POST: api/usuario/activarusuario
        //[HttpGet]
        //[Route("activarusuario/{clave}")]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<IActionResult> PutActivaUsuario(string clave)
        //{
        //    try
        //    {
        //        var usuario = _mapper.Map<string>(clave);
        //        var resultado = await _usuarioBusiness.ActivaUsuario(usuario);
        //        if (!resultado)
        //        {
        //            return BadRequest();
        //        }
        //        return NoContent();

        //    }
        //    catch (Exception ex)
        //    {
        //        return Problem(ex.Message, statusCode: (int)HttpStatusCode.BadRequest);
        //    }
        //}

        // POST: api/usuarios/validarusuario
        //[HttpPost]
        //[Route("validarusuario")]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult<UsuarioRegistroDto>> PostValidarUsuario(LoginModelDto usuarioContrasenaDto)
        //{
        //    try
        //    {
        //        var usuario = _mapper.Map<Usuario>(usuarioContrasenaDto);

        //        var resultado = await _usuarioBusiness.ValidarContrasena(usuario);
        //        if (!resultado)
        //        {
        //            return BadRequest();
        //        }
        //        return Ok();

        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest();
        //    }
        //}
    }
}
