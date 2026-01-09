using System.Collections.ObjectModel;
using CabinetStomatologic.Mobile.Models;
using CabinetStomatologic.Mobile.Services;

namespace CabinetStomatologic.Mobile;

public partial class AddAppointmentPage : ContentPage
{
    public string PatientName { get; set; }
    public ObservableCollection<Doctor> Doctors { get; set; } = new();
    public Doctor SelectedDoctor { get; set; }
    public DateTime SelectedDate { get; set; } = DateTime.Today;
    public TimeSpan SelectedTime { get; set; } = TimeSpan.Zero;

    public AddAppointmentPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDoctors();
    }

    async Task LoadDoctors()
    {
        Doctors.Clear();
        var service = new DoctorService();
        var list = await service.GetDoctors();

        foreach (var d in list)
            Doctors.Add(d);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PatientName) || SelectedDoctor == null)
        {
            await DisplayAlert("Eroare", "Completați toate câmpurile!", "OK");
            return;
        }

        var appointment = new Appointment
        {
            DoctorId = SelectedDoctor.DoctorId,
            DataProgramare = SelectedDate.Date + SelectedTime,
            Status = "Programat"
        };

        var service = new AppointmentService();
        await service.AddAppointment(appointment);

        await DisplayAlert("Succes", "Programarea a fost salvată!", "OK");

        await Navigation.PopAsync();
    }
}
