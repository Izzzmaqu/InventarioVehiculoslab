using InventarioVehiculos.Model;

namespace InventarioVehiculos.BL
{
    public interface IAdministradorDeVehiculos
    {
        Task AgregarAsync(Vehiculo vehiculo);
        Task<IEnumerable<Vehiculo>> ObtenerListaAsync();
        Task<Vehiculo?> ObtenerVehiculoAsync(int id);
        Task ActualizarAsync(Vehiculo vehiculo);
        Task EliminarAsync(int id);
    }
}
