using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabinetStomatologic.Mobile.Models;

public class Doctor
{
    public int DoctorId { get; set; }
    public string Nume { get; set; }
    public string Specializare { get; set; }
    public string ImageName { get; set; }
}
