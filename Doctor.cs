namespace HospitalManagementPractice
{
    class Doctor
    {
        public string Name { get; set; }
        public static int MaxAssignPatient { get; private set; }
        private List<Patient> patients { get; set; }

        static Doctor()
        {
            MaxAssignPatient = 20;
        }

        public Doctor()
        {
            patients = new List<Patient>();
        }

        public Doctor(string name) : this() 
        {
            Name = name;
        }

        public void AssignPatient(Patient patient)
        {
            if (patients.Count >= MaxAssignPatient)
            {
                throw new Exception("Doctor can't be assigned to more than 20 patient!");
            }
            patients.Add(patient);
        }

        public List<Patient> GetPatients()
        {
            return patients.ToList();
        }
    }
}
