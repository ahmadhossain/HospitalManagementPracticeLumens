namespace HospitalManagementPractice
{
    class Room
    {
        public string RoomNumber { get; private set; }
        public bool IsOccupied { get; private set; }
        public Patient? Patient { get; private set; }

        public Room()
        {
            IsOccupied = false;
            Patient = null;
        }

        public Room(string roomNumber) : this()
        {
            RoomNumber = roomNumber;
        }

        public void AddPatient(Patient patient)
        {
            if (IsOccupied)
                throw new Exception("This room is already filled!");

            if (patient == null)
                throw new Exception("Patient can't be null!");

            Patient = patient;
            IsOccupied = true;
        }

        public void RemovePatient()
        {
            if (Patient == null)
                throw new Exception("This room is already empty!");

            Patient = null;
            IsOccupied = false;
        }
    }
}
