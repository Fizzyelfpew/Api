using System;

namespace ConsoleApp1;

public class Digimon
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool XAntibody { get; set; }
    public List<TypeClass> Types { get; set; }


    public class TypeClass
    {
        public string Type { get; set; }
        public int Id { get; set; }
    }
}

