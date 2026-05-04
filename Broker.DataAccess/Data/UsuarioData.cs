using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class UsuarioData : IUsuariosData
    {
        private readonly DapperContext _context;
        public UsuarioData(DapperContext context)
        {
            _context = context;
        }

        public async Task<Usuario> GetUserByLogin(Usuario model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Usuario", model.mail);
            parameters.Add("Passwrd", model.pass);
            return await _context.GetAsync<Usuario>("GetUserByLogin", parameters);
        }

        public async Task<Usuario> GetUserById(int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("clienteId", id);
            return await _context.GetAsync<Usuario>("GetUserByLogin", parameters);
        }

        //Imcompleto
        public async Task<int> AddNuevoUsuario(Usuario model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Email", model.mail);
            parameters.Add("Nombres", model.nombre);
            parameters.Add("ApPaterno", model.a_paterno);
            parameters.Add("ApMaterno", model.a_materno);
            parameters.Add("Tel", model.telefono);
            parameters.Add("Passwrd", model.pass);
            parameters.Add("Clave", model.clave);
            parameters.Add("iAsociado", model.Asociado);
            parameters.Add("iEjecutivo", model.Ejecutivo);
            parameters.Add("iDesarrollador", model.Desarrollador);
            parameters.Add("iDesarrollo", model.Desarrollo);
            parameters.Add("iAsesor", model.Asesor);
            return await _context.Insert("AddNewActiveClient", parameters);
        }

        public async Task<int> GetUsuarioByEmail(string email)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Email", email);
            return await _context.GetAsync<int>("GetUsuarioByEmail", parameters);
        }

        public async Task<int> PutPassword(Usuario model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Email", model.mail);
            parameters.Add("Passwrd", model.pass);
            parameters.Add("Clave", model.clave);
            return await _context.ExecuteAsync("PutPasswordActiveClient", parameters);
        }

        public async Task<int> GetUsuarioByRFC(string rfc)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("iRFC", rfc);
            return await _context.GetAsync<int>("GetUserByRFC", parameters);
        }

        public async Task<Usuario> GetClienteById(int clienteId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@clienteId", clienteId);
            return await _context.GetQueryAsync<Usuario>("SELECT nombre, a_paterno, a_materno, rfc, mail, telefono FROM clientes WHERE id_cliente = @clienteId", parameters);
        }

        public async Task<string> PutActivaUsuario(string clave, string claveDos)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("clave", clave);
            parameters.Add("claveDos", claveDos);
            return await _context.GetAsync<string>("GetActivaUsuarioDos", parameters);
        }
    }
}
