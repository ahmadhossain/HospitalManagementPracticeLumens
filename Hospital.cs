namespace HospitalManagementPractice
{
    class Hospital
    {
        public string Name { get; set; }
        public static int MaxDoctorLimit { get; private set; }
        public static int MaxRoomLimit { get; private set; }
        private List<Ward> wards;
        private List<Room> rooms;
        private List<Doctor> doctors;
        private List<Patient> patients;

        static Hospital()
        {
            MaxDoctorLimit = 200;
            MaxRoomLimit = 20;
        }

        private Hospital()
        {
            wards = new List<Ward>();
            rooms = new List<Room>();
            doctors = new List<Doctor>();
            patients = new List<Patient>();
        }

        public Hospital(string name,Ward ward, Room room, Doctor doctor) : this()
        {
            Name = name;
            wards.Add(ward);
            rooms.Add(room);
            doctors.Add(doctor);
        }

        public void AddWard(Ward ward)
        {
            wards.Add(ward);
        }

        public List<Ward> GetWards()
        {
            return wards.ToList();
        }

        public void AddRoom(Room room)
        {
            if (rooms.Count >= MaxRoomLimit)
            {
                throw new Exception("Maximus Room limit execced!");
            }
            rooms.Add(room);
        }

        public List<Room> GetRooms()
        {
            return rooms.ToList();
        }

        public void AddDoctor(Doctor doctor)
        {
            if (doctors.Count >= MaxDoctorLimit)
            {
                throw new Exception("Maximum doctor limit exceeded!");
            }

            doctors.Add(doctor);
            Console.WriteLine("Doctor assigned successfully!");
        }

        public List<Doctor> GetDoctors()
        {
            return doctors.ToList();
        }

        public List<Patient> GetPatients()
        {
            return patients.ToList();
        }

        public void AddPatientToBed(Patient patient, Bed bed)
        {
            if (IsAdmitted(patient))
            {
                throw new Exception("Patient already admitted!");
            }

            bed.AddPatient(patient);
            patients.Add(patient);

            Console.WriteLine($"Patient {patient.Name} assigned to Bed {bed.BedNumber}.");
        }

        public void AddPatientToRoom(Patient patient, Room room)
        {
            if (IsAdmitted(patient))
            {
                throw new Exception("Patient already admitted!");
            }

            room.AddPatient(patient);
            patients.Add(patient);

            Console.WriteLine($"Patient {patient.Name} assigned to Room {room.RoomNumber}");
        }

        public void RemovePatient(Patient patient)
        {
            if (!IsAdmitted(patient))
            {
                throw new Exception("Patient is not admitted yet!");
            }

            foreach (var room in rooms)
            {
                if(room.Patient == patient)
                    room.RemovePatient();
            }

            foreach (var ward in wards)
            {
                var beds = ward.GetBeds();

                foreach (var bed in beds)
                {
                    if(bed.Patient == patient)
                        bed.RemovePatient();
                }
            }

            patients.Remove(patient);

            Console.WriteLine($"Patient {patient.Name} released successfully.");
        }

        public void AssignDoctorToPatient(Doctor doctor, Patient patient)
        {
            if (!IsAdmitted(patient))
                throw new Exception("Patient must be admitted!");

            if (patient.Doctor != null)
            {
                throw new Exception("Doctor is already assigned!");
            }

            doctor.AssignPatient(patient);

            Console.WriteLine($"Doctor {doctor.Name} assigned successfully.");
        }

        public bool IsAdmitted(Patient patient)
        {
            return patients.Contains(patient);
        }
    }
}
