using AnalisisVentas.Api.Models;

namespace AnalisisVentas.Api.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetCustomersAsync();
    }

    public class CustomerRepository : ICustomerRepository
    {
        public Task<IEnumerable<Customer>> GetCustomersAsync()
        {
            var customers = new List<Customer>
            {
                new Customer { IdCliente = 501, Nombre = "Carlos Mendoza", Email = "carlos.mendoza@email.com", Telefono = "809-555-0101", Ciudad = "Santo Domingo", Pais = "República Dominicana" },
                new Customer { IdCliente = 502, Nombre = "Ana Maria Gomez", Email = "ana.gomez@email.com", Telefono = "809-555-0102", Ciudad = "Santiago", Pais = "República Dominicana" },
                new Customer { IdCliente = 503, Nombre = "Juan Pedro Perez", Email = "juan.perez@email.com", Telefono = "809-555-0103", Ciudad = "Bogotá", Pais = "Colombia" },
                new Customer { IdCliente = 504, Nombre = "Maria Jose Fernandez", Email = "maria.fernandez@email.com", Telefono = "809-555-0104", Ciudad = "Ciudad de México", Pais = "México" },
                new Customer { IdCliente = 505, Nombre = "Luis Fernando Silva", Email = "luis.silva@email.com", Telefono = "809-555-0105", Ciudad = "San José", Pais = "Costa Rica" }
            };

            return Task.FromResult<IEnumerable<Customer>>(customers);
        }
    }
}
