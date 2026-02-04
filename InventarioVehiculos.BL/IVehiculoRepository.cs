using InventarioVehiculos.Model;

namespace InventarioVehiculos.BL
{
    public interface IVehiculoRepository
    {
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Vehiculo>> ObtenerTodosAsync();
        Task AgregarAsync(Vehiculo vehiculo);
        Task ActualizarAsync(Vehiculo vehiculo);
        Task EliminarAsync(int id);
    }
}
