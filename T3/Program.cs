using T3;
Doctor doctor = new Doctor("Абубакр Ахмедов", "Невролог", 15);
Patient patient = new Patient("Шамиль Ибрагимов", 40);

Console.WriteLine(doctor.TrPatient(patient));
Console.WriteLine(doctor.PerformMedicalExamination(patient));
Console.WriteLine(doctor.PrMed(patient, "Цитрамон"));
Console.WriteLine(doctor.PrMed(patient, "Но-шпа"));

Console.WriteLine("\nИстория лечения пациента:");
patient.GetMed();

Console.WriteLine($"\nСтаж врача: {doctor.GetExper()} лет");