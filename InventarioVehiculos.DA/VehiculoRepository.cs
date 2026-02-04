using InventarioVehiculos.Model;
using InventarioVehiculos.BL;

namespace InventarioVehiculos.DA
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private static List<Vehiculo> _vehiculos = new List<Vehiculo>();
        private static int _nextId = 1;

        public Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            var vehiculo = _vehiculos.FirstOrDefault(v => v.Id == id);
            return Task.FromResult(vehiculo);
        }

        public Task<IEnumerable<Vehiculo>> ObtenerTodosAsync()
        {
            return Task.FromResult<IEnumerable<Vehiculo>>(_vehiculos);
        }

        public Task AgregarAsync(Vehiculo vehiculo)
        {
            vehiculo.Id = _nextId++;
            _vehiculos.Add(vehiculo);
            return Task.CompletedTask;
        }

        public Task ActualizarAsync(Vehiculo vehiculo)
        {
            var vehiculoExistente = _vehiculos.FirstOrDefault(v => v.Id == vehiculo.Id);
            if (vehiculoExistente != null)
            {
                var index = _vehiculos.IndexOf(vehiculoExistente);
                _vehiculos[index] = vehiculo;
            }
            return Task.CompletedTask;
        }

        public Task EliminarAsync(int id)
        {
            var vehiculo = _vehiculos.FirstOrDefault(v => v.Id == id);
            if (vehiculo != null)
            {
                _vehiculos.Remove(vehiculo);
            }
            return Task.CompletedTask;
        }
    }
}
