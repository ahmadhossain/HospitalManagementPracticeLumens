namespace HospitalManagementPractice
{
    class Bed
    {
        public string BedNumber { get; private set; }
        public bool IsOccupied { get; private set; }
        public Patient? Patient { get; private set; }

        public Bed()
        {
            IsOccupied = false;
            Patient = null;
        }

        public Bed(string bedNumber) : this()
        {
            BedNumber = bedNumber;
        }

        public void AddPatient(Patient patient)
        {
            if (IsOccupied)
                throw new Exception("This bed is already filled!");

            if (patient == null)
                throw new Exception("Patient can't be null!");

            Patient = patient;
            IsOccupied = true;
        }

        public void RemovePatient() 
        {
            if (Patient == null) 
                throw new Exception("This bed is already empty!");

            Patient = null;
            IsOccupied = false;
        }

        public bool IsAdmitted(Patient patient)
        {
            //if (Hospital.GetPatients == null)
            //{

            //}

            return true;
        }
    }
}
