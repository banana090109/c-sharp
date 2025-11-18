namespace HospitalManagementSystem
{
    public class HospitalDemo
    {
        public void Run()
        {
            Hospital hospital = new Hospital();

            Doctor doctor1 = new Doctor(1, "Frank", "Хірург");
            Doctor doctor2 = new Doctor(2, "Iлля", "Мізкоправ");
            Doctor doctor3 = new Doctor(3, "Мужик на улице", "Мізкойоб");

            hospital.AddDoctor(doctor1);
            hospital.AddDoctor(doctor2);
            hospital.AddDoctor(doctor3);

            Patient patient1 = new Patient(1, "Доктор", 123);
            Patient patient2 = new Patient(2, "Професіонал", 1);
            Patient patient3 = new Patient(3, "Прийомний", 666);

            hospital.RegisterPatient(patient1);
            hospital.RegisterPatient(patient2);
            hospital.RegisterPatient(patient3);

            HospitalRoom room1 = new HospitalRoom(1, 245);
            HospitalRoom room2 = new HospitalRoom(2, 67);
            HospitalRoom room3 = new HospitalRoom(3, 1);

            hospital.CreateRoom(room1);
            hospital.CreateRoom(room2);
            hospital.CreateRoom(room3);

            hospital.HospitalizePatient(1, 1);
            hospital.HospitalizePatient(2, 1);
            hospital.HospitalizePatient(3, 3);

            hospital.AddMedicalRecord(new MedicalRecord(patient3, doctor3, DateTime.Now, "Курва"));
            hospital.AddMedicalRecord(new MedicalRecord(patient2, doctor3, DateTime.Now, "Тип полуживой"));
            hospital.AddMedicalRecord(new MedicalRecord(patient1, doctor3, DateTime.Now, "Етат здох"));

            Console.WriteLine("\n--- ІСТОРІЯ ПАЦІЄНТА ---");
            var history = hospital.GetPatientHistory(1);
            foreach (var record in history)
            {
                Console.WriteLine($"  Дата: {record.Date.ToShortDateString()}");
                Console.WriteLine($"  Лікар: {record.Doctor.Name}");
                Console.WriteLine($"  Опис: {record.Description}\n");
            }

            Console.WriteLine(hospital.GetStatistics());
        }
    }
}
