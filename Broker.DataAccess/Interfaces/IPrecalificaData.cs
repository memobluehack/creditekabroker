using Broker.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface IPrecalificaData
    {
        Task<int> AddNewClientPrequialify(Usuario usuario, DomicilioCliente domicilio);
        Task<bool> AddRelacionCliente(Usuario model);
        Task<bool> UpdateClientPrequalify(Usuario usuario, DomicilioCliente domicilio);
        Task<int> AddCuestionarioPrequalify(CuestionarioCompleto cuestionario, int idCliente);
        Task<int> AddNipBuroByClienteId(int idCliente, int nip);
        Task<bool> UpdateCuestionario(CuestionarioCompleto model);
        Task<CuestionarioCompleto> GetCuestionarioByClienteId(int clienteId, int cuestionarioId);
    }
}
