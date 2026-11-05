using System;
using System.Collections.Generic;

public class Student
{
    public string Name { get; set; }
    public string Klasse { get; set; }
    public int Note { get; set; }
}

public delegate void StudentAction(Student s);
public delegate bool StudentFilter(Student s);

class Program
{
    static void Main()
    {
        // Teilaufgabe 0: Mindestens 8 Schueler mit verschiedenen Klassen und Noten.
        List<Student> list = new List<Student>();
        list.Add(new Student { Name = "Anna", Klasse = "4AHIT", Note = 1 });
        list.Add(new Student { Name = "Ben", Klasse = "4BHIT", Note = 2 });
        list.Add(new Student { Name = "Clara", Klasse = "4AHIT", Note = 3 });
        list.Add(new Student { Name = "David", Klasse = "3AHIT", Note = 4 });
        list.Add(new Student { Name = "Emma", Klasse = "4AHIT", Note = 5 });
        list.Add(new Student { Name = "Felix", Klasse = "4BHIT", Note = 5 });
        list.Add(new Student { Name = "Greta", Klasse = "3AHIT", Note = 1 });
        list.Add(new Student { Name = "Hannes", Klasse = "4AHIT", Note = 2 });

        Console.WriteLine("Teilaufgabe 0: Alle Schueler");
        PrintAll(list);

        Console.WriteLine("\nTeilaufgabe 1: Delegate zuweisen und aufrufen");
        StudentAction action = PrintShort;
        action(list[0]);
        action = PrintLong;
        action(list[0]);
        // Jetzt werden neben dem Namen auch Klasse und Note ausgegeben.
        // int Foo(Student s) passt nicht: StudentAction verlangt void als Rueckgabetyp.
        // Deshalb wuerde der Compiler bei der Zuweisung einen Fehler melden.

        Console.WriteLine("\nTeilaufgabe 2: Kurze Ausgabe");
        ForEachStudent(list, PrintShort);
        Console.WriteLine("\nLange Ausgabe");
        ForEachStudent(list, PrintLong);
        Console.WriteLine("\nNoten als Text");
        ForEachStudent(list, PrintGrade);
        // Die Schleife wird nur einmal geschrieben und fuer jede Ausgabe verwendet.
        // Fuer ein neues Format schreibt man eine passende Methode und uebergibt sie.

        Console.WriteLine("\nTeilaufgabe 3: Positive Schueler");
        ForEachStudent(Filter(list, IsPositive), PrintLong);
        Console.WriteLine("\nNegative Schueler");
        ForEachStudent(Filter(list, IsNegative), PrintLong);
        Console.WriteLine("\nSchueler der 4AHIT");
        ForEachStudent(Filter(list, IsFourAHIT), PrintLong);
        Console.WriteLine("\nSehr gute Schueler (Note 1 oder 2)");
        ForEachStudent(Filter(list, IsVeryGood), PrintLong);
        // Filter enthaelt die Schleife nur einmal. Die Bedingung ist austauschbar.
        // Fuer ein neues Kriterium reicht eine weitere passende Filtermethode.

        Console.WriteLine("\nTeilaufgabe 4: Eigenen Filter waehlen");
        Console.WriteLine("Filter: 1 = alle, 2 = positive, 3 = negative, 4 = 4AHIT, 5 = sehr gut");
        Console.Write("Deine Wahl: ");
        string filterWahl = Console.ReadLine();

        StudentFilter filter;
        switch (filterWahl)
        {
            case "1": filter = All; break;
            case "2": filter = IsPositive; break;
            case "3": filter = IsNegative; break;
            case "4": filter = IsFourAHIT; break;
            case "5": filter = IsVeryGood; break;
            default:
                Console.WriteLine("Ungueltige Wahl. Es werden alle angezeigt.");
                filter = All;
                break;
        }

        Console.WriteLine("Ausgabe: 1 = kurz, 2 = lang");
        Console.Write("Deine Wahl: ");
        string ausgabeWahl = Console.ReadLine();

        switch (ausgabeWahl)
        {
            case "1": action = PrintShort; break;
            case "2": action = PrintLong; break;
            default:
                Console.WriteLine("Ungueltige Wahl. Es wird lang ausgegeben.");
                action = PrintLong;
                break;
        }

        Console.WriteLine("\nErgebnis:");
        ForEachStudent(Filter(list, filter), action);
        // 5 Filter mal 2 Ausgabeformate ergeben 10 Kombinationen.
        // Dafuer braucht man 5 Filtermethoden und 2 Ausgabemethoden.
        // Filter und ForEachStudent werden fuer alle Kombinationen wiederverwendet.
    }

    static void PrintAll(List<Student> list)
    {
        foreach (Student s in list)
        {
            PrintLong(s);
        }
    }

    static void PrintShort(Student s)
    {
        Console.WriteLine(s.Name);
    }

    static void PrintLong(Student s)
    {
        Console.WriteLine(s.Name + ", " + s.Klasse + ", Note: " + s.Note);
    }

    static void PrintGrade(Student s)
    {
        string notenText;
        switch (s.Note)
        {
            case 1: notenText = "Sehr gut"; break;
            case 2: notenText = "Gut"; break;
            case 3: notenText = "Befriedigend"; break;
            case 4: notenText = "Genuegend"; break;
            case 5: notenText = "Nicht genuegend"; break;
            default: notenText = "Ungueltige Note"; break;
        }
        Console.WriteLine(s.Name + ": " + notenText);
    }

    static void ForEachStudent(List<Student> list, StudentAction action)
    {
        foreach (Student s in list)
        {
            action(s);
        }
    }

    static List<Student> Filter(List<Student> list, StudentFilter filter)
    {
        List<Student> result = new List<Student>();
        foreach (Student s in list)
        {
            if (filter(s))
            {
                result.Add(s);
            }
        }
        return result;
    }

    static bool IsPositive(Student s)
    {
        return s.Note >= 1 && s.Note <= 4;
    }

    static bool IsNegative(Student s)
    {
        return s.Note == 5;
    }

    static bool IsFourAHIT(Student s)
    {
        return s.Klasse == "4AHIT";
    }

    static bool IsVeryGood(Student s)
    {
        return s.Note == 1 || s.Note == 2;
    }

    static bool All(Student s)
    {
        return true;
    }

    // Reflexion:
    // 1. Ein Delegate ist ein Typ, der auf eine passende Methode verweist.
    //    Damit kann man eine Methode speichern und als Parameter weitergeben.
    // 2. StudentFilter bekommt einen Student und gibt bool zurueck.
    //    Dazu passen IsPositive, IsNegative, IsFourAHIT, IsVeryGood und All.
    // 3. Man kann Bedingungen und Ausgaben austauschen, ohne die Schleifen zu aendern.
}
