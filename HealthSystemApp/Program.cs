using System;
using System.Collections.Generic;
using System.Linq;

// Generic Repository Class
public class Repository<T>
{
    private List<T> items = new();

    public void Add(T item) => items.Add(item);
    public List<T> GetAll() => new(items);
    public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
    public bool Remove(Func<T, bool> predicate)
    {
        var item = items.FirstOrDefault(predicate);
        if (item != null)
        {
            items.Remove(item);
            return true;
        }
        return false;
    }
}

// Patient Class
public class Patient
{
    public int Id;
    public string Name;
    public int Age;
    public string Gender;

    public Patient(int id, string name, int age, string gender)
    {
        Id = id;
        Name = name;
        Age = age;
        Gender = gender;
    }

    public override string ToString() => $"{Id}: {Name}, {Age}yrs, {Gender}";
}

// Prescription Class
public class Prescription
{
    public int Id;
    public int PatientId;
    public string MedicationName;
    public DateTime DateIssued;

    public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
    {
        Id = id;
        PatientId = patientId;
        MedicationName = medicationName;
        DateIssued = dateIssued;
    }

    public override string ToString() => $"{MedicationName} (Issued: {DateIssued:yyyy-MM-dd})";
}

// Main Healthcare System App
public class HealthSystemApp
{
    private Repository<Patient> _patientRepo = new();
    private Repository<Prescription> _prescriptionRepo = new();
    private Dictionary<int, List<Prescription>> _prescriptionMap = new();

    // Add patients & prescriptions
    public void SeedData()
    {
        _patientRepo.Add(new Patient(1, "John Doe", 30, "Male"));
        _patientRepo.Add(new Patient(2, "Jane Smith", 25, "Female"));

        _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Now.AddDays(-5)));
        _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now));
        _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Now.AddDays(-2)));
    }

    // Group prescriptions by patient
    public void BuildPrescriptionMap()
    {
        foreach (var p in _prescriptionRepo.GetAll())
        {
            if (!_prescriptionMap.ContainsKey(p.PatientId))
                _prescriptionMap[p.PatientId] = new List<Prescription>();
            _prescriptionMap[p.PatientId].Add(p);
        }
    }

    // Print all patients
    public void PrintAllPatients()
    {
        Console.WriteLine("\n--- All Patients ---");
        foreach (var p in _patientRepo.GetAll())
            Console.WriteLine(p);
    }

    // Print prescriptions for a specific patient
    public void PrintPrescriptionsForPatient(int id)
    {
        Console.WriteLine($"\n--- Prescriptions for Patient {id} ---");
        if (_prescriptionMap.ContainsKey(id))
        {
            foreach (var pres in _prescriptionMap[id])
                Console.WriteLine(pres);
        }
        else
        {
            Console.WriteLine("No prescriptions found.");
        }
    }

    // Main method
    public static void Main()
    {
        var app = new HealthSystemApp();
        app.SeedData();
        app.BuildPrescriptionMap();
        app.PrintAllPatients();
        app.PrintPrescriptionsForPatient(1);
    }
}
