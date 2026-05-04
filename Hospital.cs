namespace HospitalManagementPractice
{
    class Hospital
    {
        public string Name { get; set; }
        public static int MaxDoctorLimit { get; private set; }
        private List<Ward> wards { get; set; }
        private List<Room> rooms { get; set; }
        private List<Doctor> doctors { get; set; }

        private List<Patient> patients { get; set; }

        static Hospital()
        {
            MaxDoctorLimit = 200;
        }

        public Hospital()
        {
            wards = new List<Ward>();
            rooms = new List<Room>();
            doctors = new List<Doctor>();
            patients = new List<Patient>();
        }

        public Hospital(string name) : this()
        {
            Name = name;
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
            //if (rooms.Count >= 20)
            //{
            //    throw new Exception("");
            //}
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
        }

        public void AddPatientToRoom(Patient patient, Room room)
        {
            if (IsAdmitted(patient))
            {
                throw new Exception("Patient already admitted!");
            }

            room.AddPatient(patient);
            patients.Add(patient);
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
        }

        public bool IsAdmitted(Patient patient)
        {
            return patients.Contains(patient);
        }
    }
}
