namespace C48_API_Project_G02.Entities;

public enum DoctorTitle { Consultant, Specialist, Resident }

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorTitle Title { get; set; }
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;
}