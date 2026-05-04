namespace HospitalManagementPractice
{
    class Ward
    {
        public string WardNumber { get; set; }
        public static int MaxBedCapacity { get; private set; }
        private List<Bed> beds { get; set; }

        static Ward()
        {
            MaxBedCapacity = 20;
        }

        public Ward()
        {
            beds = new List<Bed>();
        }

        public Ward(string wardNumber) : this() 
        {
            WardNumber = wardNumber;
        }

        public void AddBed(Bed b)
        {
            if (beds.Count >= MaxBedCapacity)
            {
                throw new Exception("Maximum Bed Capacity exceded!");
            }
            beds.Add(b);
        }

        public List<Bed> GetBeds()
        {
            return beds.ToList();
        }
    }
}
