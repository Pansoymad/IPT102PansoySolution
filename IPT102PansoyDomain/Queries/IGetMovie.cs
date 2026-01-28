using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102PansoyDomain.Models;
namespace IPT102PansoyDomain.Queries
{
    internal interface IGetMovie
    {
        Task<MovieModel?> ExecuteAsync(string code);

    }
}
