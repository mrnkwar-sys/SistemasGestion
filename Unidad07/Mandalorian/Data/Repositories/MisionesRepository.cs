using Data.DataSources;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    /// <summary>Implementa el acceso a misiones delegando el almacenamiento en MisionesDataSource.</summary>
    public class MisionesRepository : IMisionesRepository
    {
        private readonly MisionesDataSource _dataSource;

        /// <summary>Construye el repositorio con su fuente de datos.</summary>
        public MisionesRepository(MisionesDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        /// <summary>Obtiene todas las misiones de la fuente de datos.</summary>
        public List<Mision> GetMisiones() => _dataSource.GetMisiones();

        /// <summary>Busca una misión por Id sin depender de la posición en la lista.</summary>
        public Mision? GetMisionPorId(int id) =>
            _dataSource.GetMisiones().FirstOrDefault(mision => mision.Id == id);
    }
}
