using Dapper;
using IPT102PansoyDomain.Models;
using IPT102PansoyFramework.Extensions;
using IPT102PansoyRepository.Interfaces;
using System.Threading.Tasks;

namespace IPT102PansoyFramework.Commands
{
    public class CreateMovie
    {
        private readonly string _connectionName = "DefaultConnection";
        private readonly string _storedProcedureName;
        private readonly IRepository _repository;

        public CreateMovie(IRepository repository)
        {
            _storedProcedureName = "[dbo].[CreateMovie]";
            _repository = repository;
        }

        public async Task<bool> ExecuteAsync(MovieModel model)
        {
            var parameters = model.ToMovieDynamicParameters();
            return await _repository.SaveDataAsync(_connectionName, _storedProcedureName, parameters);
        }
    }
}
