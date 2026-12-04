using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalManagementSystem
{
    //parent class
    class Patient
    {
        private int id;
        private string name;
        private int age;
        private string disease;

        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                if (value > 0)
                {
                    id = value;
                }
                else
                {
                    throw new Exception("Invaild Patient ID.");
                }
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    name = value;
                }
                else
                {
                    throw new Exception("Name cannot be empty.");
                }
            }
        }
        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (value > 0)
                {
                    age = value;
                }
                else
                {
                    throw new Exception("Invalid age.");
                }
            }
        }
        public string Disease
        {
            get
            {
                return disease;
            }
            set
            {
                disease = value;
            }
        }

        public override string ToString()
        {
            return $"Patient ID: {Id}, Name: {Name}, Age:{age}, Disease: {disease}";
        }
    }

    //doctor class
    class Doctor
    {
        private int id;
        private string name;
        private string specialization;

        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                if (value > 0)
                {
                    id = value;
                }
                else
                {
                    throw new Exception("Invalid Doctor ID.");
                }
            }
        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    name = value;
                }
                else
                {
                    throw new Exception("Doctor name cannot be empty.");
                }
            }
        }

        public string Specialization
        {
            get
            {
                return specialization;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    specialization = value;
                }
                else
                {
                    throw new Exception("Specialization cannot be empty.");
                }
            }
        }

        public override string ToString()
        {
            return $"Doctor ID: {id}, Name: {Name}, Specialization: {Specialization}";
        }
    }

    //appontment class
    class Appointment
    {
        public int AppointmentId { get; set; }
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime Date { get; set; }

        public override string ToString()
        {
            return $"Appointment ID: {AppointmentId}, Patient: {Patient.Name}, Doctor: {Doctor.Name} ,Date: {Date.ToShortDateString()} ";
        }
    }

    class HospitalSystem
    {
        private List<Patient> patients = new List<Patient>();
        private List<Doctor> doctors = new List<Doctor>();
        private List<Appointment> appointments = new List<Appointment>();
        private int appointmentCounter = 1;

        //add method
        public void AddPatient(Patient p) => patients.Add(p);
        public void AddDoctor(Doctor d) => doctors.Add(d);

        //update methods
        public void UpdatePatient(int id, string newName, int newAge, string newDisease)
        {
            var patient = patients.FirstOrDefault(p => p.Id == id);
            if (patient != null)
            {
                patient.Name = newName;
                patient.Age = newAge;
                patient.Disease = newDisease;
                Console.WriteLine("Patient updated successfully.");
            }
            else
            {
                Console.WriteLine("Patient not found.");
            }
        }

        public void UpdateDoctor(int id, string newName, string newSpec)
        {
            var doctor = doctors.FirstOrDefault(d => d.Id == id);
            if (doctor != null)
            {
                doctor.Name = newName;
                doctor.Specialization = newSpec;
                Console.WriteLine("Doctor updated successfully.");
            }
            else
            {
                Console.WriteLine("Doctor not found");
            }
        }

        //search methods
        public Patient searchPatient(int id) => patients.FirstOrDefault(p => p.Id == id);
        public Doctor searchDoctor(int id) => doctors.FirstOrDefault(d => d.Id == id);

        //Appoinment method
        public void ScheduleAppointment(int patientId, int doctorId, DateTime date)
        {
            var patient = searchPatient(patientId);
            var doctor = searchDoctor(doctorId);

            if(patient == null || doctor == null)
            {
                Console.WriteLine("Invalid patient or doctor ID.");
                return;
            }

            appointments.Add(new Appointment
            {
                AppointmentId = appointmentCounter++,
                Patient = patient,
                Doctor = doctor,
                Date = date
            });

            Console.WriteLine("Appointment scheduled successfully.");
        }

        public void ViewAppointments()
        {
            if(appointments.Count == 0) {
                Console.WriteLine("No appointments found.");
            } else {
                Console.WriteLine("\nScheduled Appointment:");
                foreach (var appt in appointments) 
                {
                    Console.WriteLine(appt);
                }
            }
        }

        public void CancelAppointment(int id)
        {
            var appt = appointments.FirstOrDefault(a => a.AppointmentId == id);
            if(appt != null)
            {
                appointments.Remove(appt);
                Console.WriteLine("Appointment cancelled successfully.");
            }
            else 
            {
                Console.WriteLine("Appointment not found.");
            }
        }

        //display methods
        public void showAllPatients() 
        {
            Console.WriteLine("\nPatients List: ");
            if(patients.Count == 0) 
            {
                Console.WriteLine("No patient found.");
            }
            else 
            {
                patients.ForEach(p => Console.WriteLine(p));
            }
        }

        public void showAllDoctors()
        {
            Console.WriteLine("\n Doctors List:");
            if(doctors.Count == 0) 
            {
                Console.WriteLine("No doctor found.");
            }
            else 
            {
                doctors.ForEach(d => Console.WriteLine(d));
            }
        }
    }
    
    //main program
    class Program
    {
        static void Main() 
        {
            HospitalSystem hospital = new HospitalSystem();

            //Add patients
            hospital.AddPatient(new Patient {Id = 1, Name = "Alice", Age = 30, Disease = "Flu"});
            hospital.AddPatient(new Patient {Id = 2, Name = "Bob", Age = 45, Disease = "Diabetes"});

            //Add doctors
            hospital.AddDoctor(new Doctor { Id = 101, Name = "Dr. Smith", Specialization = "Cardiology"});
            hospital.AddDoctor(new Doctor {Id = 102, Name = "Dr. Brown", Specialization = "Neurology"});

            //View Initial records
            hospital.showAllPatients();
            hospital.showAllDoctors();

            //Schedule Appointments
            hospital.ScheduleAppointment(1, 101, new DateTime(2025, 10, 20));
            hospital.ScheduleAppointment(2, 102, new DateTime(2025, 10, 21));

            hospital.ViewAppointments();

            //Update and cancle
            hospital.UpdatePatient(1, "Alice Johnson", 31, "Cold");
            hospital.CancelAppointment(1);

            //Final Summary
            hospital.showAllPatients();
            hospital.ViewAppointments();

            Console.WriteLine("\nProgram finished successfully.");
        }
    }    
}