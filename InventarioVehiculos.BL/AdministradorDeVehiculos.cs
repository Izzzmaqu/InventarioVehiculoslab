using InventarioVehiculos.Model;

namespace InventarioVehiculos.BL
{
    public class AdministradorDeVehiculos : IAdministradorDeVehiculos
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public AdministradorDeVehiculos(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        public async Task AgregarAsync(Vehiculo vehiculo)
        {
            if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
                throw new ArgumentException("El modelo no puede estar vacío");

            if (vehiculo.Anio < 1886 || vehiculo.Anio > 2027)
                throw new ArgumentException("Año inválido");

            if (!Enum.IsDefined(typeof(MarcaVehiculo), vehiculo.Marca))
                throw new ArgumentException("Marca inválida");

            await _vehiculoRepository.AgregarAsync(vehiculo);
        }

        public async Task<IEnumerable<Vehiculo>> ObtenerListaAsync()
        {
            return await _vehiculoRepository.ObtenerTodosAsync();
        }

        public async Task<Vehiculo?> ObtenerVehiculoAsync(int id)
        {
            return await _vehiculoRepository.ObtenerPorIdAsync(id);
        }

        public async Task ActualizarAsync(Vehiculo vehiculo)
        {
            var vehiculoExistente = await _vehiculoRepository.ObtenerPorIdAsync(vehiculo.Id);
            if (vehiculoExistente == null)
                throw new KeyNotFoundException($"Vehículo con ID {vehiculo.Id} no encontrado");

            if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
                throw new ArgumentException("El modelo no puede estar vacío");

            if (vehiculo.Anio < 1886 || vehiculo.Anio > 2027)
                throw new ArgumentException("Año inválido");

            if (!Enum.IsDefined(typeof(MarcaVehiculo), vehiculo.Marca))
                throw new ArgumentException("Marca inválida");

            vehiculoExistente.Marca = vehiculo.Marca;
            vehiculoExistente.Anio = vehiculo.Anio;
            vehiculoExistente.Modelo = vehiculo.Modelo;
            vehiculoExistente.DobleTraccion = vehiculo.DobleTraccion;

            await _vehiculoRepository.ActualizarAsync(vehiculoExistente);
        }

        public async Task EliminarAsync(int id)
        {
            var vehiculo = await _vehiculoRepository.ObtenerPorIdAsync(id);
            if (vehiculo == null)
                throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado");

            await _vehiculoRepository.EliminarAsync(id);
        }
    }
}
