using System;


    public class Person
{
    private string name;
    private string id;
    public string Name
    {
        get{return this.name;}
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre no puede estar vacío");
            }
            this.name=value;
        }
    }
    public string Id
    {
        get{return this.id;}
        set
        {
            if (!IdUtils.IdIsValid(value))
            {
                throw new ArgumentException($"La cedula '{value} no es valida");
            }
            this.id=value;
        }
    }
    public Person (string name, string id)
    {
        this.Name=name;
        this.Id=id;
    }
    public void IntroduceYourself()
    {
        Console.WriteLine(
            $"soy {this.Name} y mi cedula es {this.Id}"
        );
    }
}



    

