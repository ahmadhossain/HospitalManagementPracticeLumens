namespace HospitalManagementPractice
{
    class Patient
    {
        public string Name { get; set; }
        public MedicalRecord? MedicalRecord { get; set; }
        public Doctor? Doctor { get; private set; }

        public Patient()
        {
            MedicalRecord = null;
            Doctor = null;
        }

        public Patient(string name) : this()
        {
            Name = name;
        }

    }
}
