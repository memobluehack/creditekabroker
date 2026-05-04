using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Services;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Business
{
    public class UsuarioBusiness : IUsuarioBusiness
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUsuariosData _usuarioData;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly RelacionClienteSettings _relacionClienteSettings;
        private readonly IOptions<EmailSettings> _emailSettings;
        private readonly EmailServices _emailServices;
        public UsuarioBusiness(IHttpContextAccessor httpContextAccessor,
                                IUsuariosData usuariosData,
                                IPasswordHasher<Usuario> passwordHasher,
                                IOptions<RelacionClienteSettings> relacionClienteSettings,
                                IOptions<EmailSettings> emailSettings)
        {
            _httpContextAccessor = httpContextAccessor;
            _usuarioData = usuariosData;
            _passwordHasher = passwordHasher;
            _relacionClienteSettings = relacionClienteSettings.Value;
            _emailSettings = emailSettings;
            _emailServices = new EmailServices(_emailSettings);
        }

        public async Task<bool> ActivaUsuario(string clave) {
            string claveDos = Guid.NewGuid().ToString();
            var mail = await _usuarioData.PutActivaUsuario(clave, claveDos);
            if (string.IsNullOrEmpty(mail))
            {
                throw new Exception($"No se pudo activar el cliente.");
            }

            /// Envío Email
            CultureInfo culture = new CultureInfo("es-MX");
            string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Usuario\\TemplateConfirmaUsuario.html";
            StreamReader str = new StreamReader(FilePath);
            string MailText = str.ReadToEnd();
            str.Close();

            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = _httpContextAccessor.HttpContext.Request.Scheme;
            uriBuilder.Port = _httpContextAccessor.HttpContext.Request.Host.Port.Value;
            uriBuilder.Host = _httpContextAccessor.HttpContext.Request.Host.Host;
            uriBuilder.Path = _httpContextAccessor.HttpContext.Request.Path.ToString();

            bool sendMail = await _emailServices.EnviarEmail(mail, "Usuario Activo", MailText);
            if (!sendMail)
                throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
            /// Termina Envío Email

            return sendMail;
        }

        public async Task<Usuario> Agregar(Usuario usuario)
        {
            try
            {
                bool userExists = await _usuarioData.GetUsuarioByEmail(usuario.mail) > 0;
                if (userExists)
                {
                    throw new Exception("El usuario ya existe.");
                }

                usuario.clave = Guid.NewGuid().ToString();
                usuario.username = usuario.mail;
                usuario.Asociado = _relacionClienteSettings.Asociado;
                usuario.Ejecutivo = _relacionClienteSettings.Ejecutivo;
                usuario.Desarrollador = _relacionClienteSettings.Desarrollador;
                usuario.Desarrollo = _relacionClienteSettings.Desarrollo;
                usuario.Asesor = _relacionClienteSettings.Asesor;
                usuario.pass = usuario.pass; //_passwordHasher.HashPassword(usuario, usuario.pass);
                int clienteId = await _usuarioData.AddNuevoUsuario(usuario);
                if (clienteId == 0)
                {
                    throw new Exception("El usuario no pudo ser creado.");
                }

                usuario.id_cliente = clienteId;

                /// Envío Email
                CultureInfo culture = new CultureInfo("es-MX");
                string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Usuario\\TemplateConfirmaUsuario.html";
                StreamReader str = new StreamReader(FilePath);
                string MailText = str.ReadToEnd();
                str.Close();

                UriBuilder uriBuilder = new UriBuilder();
                uriBuilder.Scheme = _httpContextAccessor.HttpContext.Request.Scheme;
                uriBuilder.Port = _httpContextAccessor.HttpContext.Request.Host.Port.Value;
                uriBuilder.Host = _httpContextAccessor.HttpContext.Request.Host.Host;
                uriBuilder.Path = _httpContextAccessor.HttpContext.Request.Path.ToString();

                //MailText = MailText
                //                .Replace("[url]", $"{uriBuilder.Scheme}://{uriBuilder.Host}:{uriBuilder.Port}{uriBuilder.Path}/activarusuario/{usuario.clave}");


                bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "Usuario Nuevo.", MailText);
                if (!sendMail)
                    throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
                /// Termina Envío Email
            }
            catch (Exception excepcion)
            {
                //_logger.LogError($"Error en {nameof(Agregar)}: " + excepcion.Message);
                throw;
            }
            return usuario;
        }

        public async Task<bool> CambiarContrasena(Usuario usuario)
        {
            bool updatePassword = false;
            //usuarioBd.pass = _passwordHasher.HashPassword(usuarioBd, usuario.pass);
            try
            {
                bool userExists = await _usuarioData.GetUsuarioByEmail(usuario.mail) > 0;
                if (!userExists)
                {
                    throw new Exception("El usuario no existe.");
                }

                usuario.clave = Guid.NewGuid().ToString();
                updatePassword = await _usuarioData.PutPassword(usuario) > 0;
                if (!updatePassword)
                {
                    throw new Exception("El password no se pudo cambiar.");
                }

                /// Envío Email
                CultureInfo culture = new CultureInfo("es-MX");
                string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Usuario\\TemplateActivaUsuario.html";
                StreamReader str = new StreamReader(FilePath);
                string MailText = str.ReadToEnd();
                str.Close();

                UriBuilder uriBuilder = new UriBuilder();
                uriBuilder.Scheme = _httpContextAccessor.HttpContext.Request.Scheme;
                uriBuilder.Port = _httpContextAccessor.HttpContext.Request.Host.Port.Value;
                uriBuilder.Host = _httpContextAccessor.HttpContext.Request.Host.Host;
                uriBuilder.Path = _httpContextAccessor.HttpContext.Request.Path.ToString();

                //MailText = MailText
                //                .Replace("[url]", $"{uriBuilder.Scheme}://{uriBuilder.Host}:{uriBuilder.Port}/api/usuario/activarusuario/{usuario.clave}");


                bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "Cambio de contraseña", MailText);
                if (!sendMail)
                    throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
                /// Termina Envío Email


                //return await _usuarioData..SaveChangesAsync() > 0 ? true : false;
            }
            catch (Exception excepcion)
            {
                //_logger.LogError($"Error en {nameof(CambiarContrasena)}: " + excepcion.Message);
                throw;
            }
            return updatePassword;
        }

        public async Task<Usuario> ObtenerAsync(int id)
        {
            return await _usuarioData.GetUserById(id);
            //return await _dbSet.Include(usuario => usuario.Perfil)
                                //.SingleOrDefaultAsync(c => c.Id == id && c.Estatus == EstatusUsuario.Activo);
        }

        public async Task<bool> ValidarContrasena(Usuario usuario)
        {
            var usuarioBd = await _usuarioData.GetUserByLogin(usuario);
            try
            {
                var resultado = _passwordHasher.VerifyHashedPassword(usuarioBd, usuarioBd.pass, usuario.pass);
                return resultado == PasswordVerificationResult.Success ? true : false;
            }
            catch (Exception excepcion)
            {
                //_logger.LogError($"Error en {nameof(ValidarContrasena)}: " + excepcion.Message);
            }
            return false;
        }

        public async Task<(bool resultado, Usuario usuario)> ValidarDatosLogin(Usuario datosLoginUsuario)
        {
            var usuarioBd = await _usuarioData.GetUserByLogin(datosLoginUsuario);

            if (usuarioBd != null)
            {
                try
                {
                    var resultado = _passwordHasher.VerifyHashedPassword(usuarioBd, usuarioBd.pass, datosLoginUsuario.pass);
                    //return (resultado == PasswordVerificationResult.Success ? true : false, usuarioBd);
                    return (true, usuarioBd);
                }
                catch (Exception excepcion)
                {
                    //_logger.LogError($"Error en {nameof(ValidarDatosLogin)}: " + excepcion.Message);
                }
            }
            return (false, null);
        }
    }
}
