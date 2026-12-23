//Pabotniki ilya = new Manager();
//ProverkaTipa(ilya);
////ProverkaTipa(gena);

//Pabotniki? bob = new Pabotniki();
//Pabotniki? gena = null;

//ProverkaTipa(ilya);
//ProverkaTipa(gena);
//ProverkaTipa(bob);

//Pabotniki gleb = new Pabotniki();
//Pabotniki denis = new Manager(); // UPCAST: базовый тип хранит наследника
//ProverkaTipa(gleb); // Объект не найден в Manager
//ProverkaTipa(denis);    // Manager => работает
////denis.Work();

//Pabotniki gleb = new Manager() { IsOnActiv = true };
//Pabotniki ilya = new Manager() { IsOnActiv = false };

//ProverkaTipa(ilya);
//ProverkaTipa(gleb);

//void ProverkaTipa(Pabotniki? emp)
//{
//    switch (emp)
//    {
//        case Manager manager when !manager.IsOnActiv:
//            manager.Work();
//            break;
//        case null:
//            Console.WriteLine("Pabotnik не найден");
//            break;
//        default:
//            Console.WriteLine("Pabotnik не работает");
//            break;
//    }
//}


//class Pabotniki
//{
//    public virtual void Work() => Console.WriteLine("Pabotnik => работает");
//}
//class Manager : Pabotniki
//{
//    public override void Work() => Console.WriteLine("Manager => работает");
//    public bool IsOnActiv { get; set; }

//}



//void ProverkaTipa(Pabotniki? emp)
//{
//    switch (emp)
//    {
//        case Manager manager:
//            manager.Work();
//            break;
//        case null:
//            Console.WriteLine("Объект не найден");
//            break;
//        case Pabotniki pabotnik:
//            pabotnik.Work();
//            break;
//        default:
//            Console.WriteLine("Объект не найден в Manager");
//            break;
//    }
//}



//void ProverkaTipa(Pabotniki? emp)
//{
//    if (emp is not null)
//        emp.Work();
//}

//void ProverkaTipa(Pabotniki emp)
//{
//if (emp is Manager manager && manager.IsOnActiv == false)
//{
//manager.Work();
//}
//else
//{
//Console.WriteLine("Преобразование не допустимо");
//}
//}

//class Pabotniki
//{
//    public virtual void Work() => Console.WriteLine("Pabotnik => работает");
//}
//class Manager : Pabotniki
//{
//    public override void Work() => Console.WriteLine("Manager => работает");
//    public bool IsOnActiv { get; set; }

//}

////////////////////////////////////////////////////////

//var message = "Есть письмо?";
//if (message is "Есть письмо?")
//{
//    Console.WriteLine("Да есть именно такое письмо");
//}
//else
//{
//    Console.WriteLine("Нет такого письма нет!");
//}
/////////////////////////////////////////////////////////
///

Person ilya = new Person { Language = "Русский", Status = "Резидент", Name = "Илья" };
Person gleb = new Person { Language = "Узбекский", Status = "Неезидент", Name = "Глеб" };
Person daviv = new Person { Language = "Английский", Status = "Нерезедент", Name = "Давид" };

SayHello(ilya);
SayHello(gleb);
SayHello(gleb);

void SayHello(Person person)
{
    if (person is Person { Language: "Узбекский"})
    {
        Console.WriteLine("Салам");
    }
    else if (person is Person { Language : "Русский"})
    {
        Console.WriteLine("Привет");
    }
    else if (person is Person { Language : "Английский" })
    {
        Console.WriteLine("Привет православный");
    }
    else
    {
        Console.WriteLine("Hello");
    }
}


class Person
{
    public string Name { get; set; } = "";
    public string Status { get; set; } = "";
    public string Language { get; set; } = "";
}
