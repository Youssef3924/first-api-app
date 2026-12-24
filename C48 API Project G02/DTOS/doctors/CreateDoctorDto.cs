namespace C48_API_Project_G02.DTOS.doctors
{
    public class CreateDoctorDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
    }
}
