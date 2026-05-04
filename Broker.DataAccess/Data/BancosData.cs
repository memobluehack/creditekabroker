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
    public class BancosData : IBancosData
    {
        private readonly DapperContext _context;
        public BancosData(DapperContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Banco>> GetListBancos()
        {
            return await _context.GetAllAsync<Banco>("GetListBancos", null);
        }
    }
}
