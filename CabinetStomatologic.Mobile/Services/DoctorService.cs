using System.Net.Http.Json;
using CabinetStomatologic.Mobile.Models;

namespace CabinetStomatologic.Mobile.Services;

public class DoctorService
{
    private readonly HttpClient _client;

    public DoctorService()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://10.0.2.2:7014")
        };
    }

    public async Task<List<Doctor>> GetDoctors()
    {
        return await _client.GetFromJsonAsync<List<Doctor>>("api/Doctors");
    }
}
