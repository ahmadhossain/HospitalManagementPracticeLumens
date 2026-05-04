using HospitalManagementPractice;

try
{
    var hospital = new Hospital("NHS");

    var bed = new Bed("b1");
    var ward = new Ward("w1");

    ward.AddBed(bed);

    var room = new Room("r1");
    var doctor = new Doctor("d1");

    hospital.AddWard(ward);
    hospital.AddRoom(room);
    hospital.AddDoctor(doctor);

    var patient = new Patient("John");
    var patient2 = new Patient("Nick");

    hospital.AddPatientToRoom(patient, room);
    //hospital.AddPatientToRoom(patient2, room);
} 
catch(Exception e)
{
    Console.WriteLine(e);
}