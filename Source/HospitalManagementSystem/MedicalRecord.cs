namespace HospitalManagementSystem
{
    public class MedicalRecord
    {
        public Patient Patient { get;  set; }
        public  Doctor Doctor { get;  set; }
        public DateTime Date;
        public string Description;

        public MedicalRecord(Patient patient, Doctor doctor, DateTime date, string description)
        {
            Patient = patient;
            Doctor = doctor;
            Date = date;
            Description = description;
        }
    }
}
