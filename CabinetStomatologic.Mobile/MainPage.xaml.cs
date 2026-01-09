using System.Net.Http.Json;
using CabinetStomatologic.Mobile.Services;
namespace CabinetStomatologic.Mobile;

using CabinetStomatologic.Mobile.Models;
using System.Collections.ObjectModel;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Doctor> Doctors { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
        _ = LoadDoctors();
    }


    async Task LoadDoctors()
    {
        try
        {
            var service = new DoctorService();
            var list = await service.GetDoctors();

            Doctors.Clear();

            int index = 0;
            foreach (var d in list)
            {
                // asociem imagini
                d.ImageName = index == 0 ? "med2.jpg" : "med1.jpg";
                index++;

                Doctors.Add(d);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare API", ex.Message, "OK");
        }
    }

    private async void OnAppointmentsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AppointmentsPage());
    }

    private async void OnAddAppointmentClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddAppointmentPage());
    }


}
