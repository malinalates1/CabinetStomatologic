using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using CabinetStomatologic.Mobile.Models;

namespace CabinetStomatologic.Mobile.Services
{
    public class AppointmentService
    {
        private readonly HttpClient _client;

        public AppointmentService()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("http://10.0.2.2:7014/")
            };
        }

        // ADAUGARE programare
        public async Task AddAppointment(Appointment appointment)
        {
            await _client.PostAsJsonAsync("api/Appointments", appointment);
        }

        // LISTA programări
        public async Task<List<Appointment>> GetAppointments()
        {
            return await _client.GetFromJsonAsync<List<Appointment>>("api/Appointments");
        }
    }
}
