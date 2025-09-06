using yakovleva_pr1;

Console.WriteLine("Программа \"Список студентов\"");
Console.WriteLine("Запись студентов. Чтобы закончить, напишите \"стоп\"");
Console.WriteLine("Чтобы начать и продолжить нажмите \"Enter\"");
while (Console.ReadLine().ToLower().Trim() != "стоп")
{
    try
    {
        Console.Write("\nВведите имя студента: ");
        string name = Console.ReadLine().Trim();
        Console.Write("Введите фамилию студента: ");
        string surname = Console.ReadLine().Trim();
        Console.Write("Введите возраст студента: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (name == "" || surname == "" || age < 15 || age > 50)
        {
            Console.WriteLine("Неверный ввод данных. Все поля должны быть заполнены." +
                " Возраст должен быть указзан в диапазоне от 15 до 50");
        }
        else
        {
            try
            {
                Student.ValidName(name);
                Student.ValidName(surname);
                Student.AddStudent(new Student(name, surname, age));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
    catch
    {
        Console.WriteLine("Некорректный ввод возраста");
    }
}

Console.WriteLine("\nСписок студентов:");

try
{
    Console.WriteLine(Student.PrintAllStudents());
    Console.WriteLine($"\nКоличество студентов = {Student.students.Count}");
    Console.WriteLine($"Самый старший студент: {Student.OlderStudent().Info()}");
    Console.WriteLine($"Самый младший студент: {Student.YoungerStudent().Info()}");
    Console.WriteLine($"Средний возраст {Student.AvgAge()}");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}
