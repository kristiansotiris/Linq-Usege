using System;
using System.Collections.Generic;
using System.Text;

namespace LiqnApplication
{
    internal class University(int id, string name)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;

        public override string ToString()
        {
            return $"University Id: {Id}, Name: {Name}";
        }
    }
}
