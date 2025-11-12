using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW3_Operator_Overloading
{
    internal class Town(string name, int population)
    {
        public string Name { get; set; } = name;
        public int Population { get; set; } = population;

        public static Town operator +(Town town, int increase)
        {
            if (increase < 0) throw new ArgumentException("Отрицательное значение");
            return new Town(town.Name, town.Population + increase);
        }
        public static Town operator -(Town town, int decrease)
        {
            if (decrease < 0) throw new ArgumentException("Отрицательное значение");
            return new Town(town.Name, town.Population - decrease);
        }
        public static bool operator ==(Town town1, Town town2)
        {
            if (town1.Population == town2.Population)
                return true;
            else
                return false;
        }
        public static bool operator !=(Town town1, Town town2)
        {
            if (town1.Population != town2.Population)
                return true;
            else
                return false;
        }
        public static bool operator >(Town town1, Town town2)
        {
            if (town1.Population > town2.Population)
                return true;
            else
                return false;
        }
        public static bool operator <(Town town1, Town town2)
        {
            if (town1.Population < town2.Population)
                return true;
            else
                return false;
        }
        public override bool Equals(object? obj)
        {
            if (obj is not Town secondTown)
                return false;

            return Population == secondTown.Population;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Population);
        }
        public static void ShowWork(Town firstTown, Town secondTown = null)
        {
            #region Populationchanges
            Console.WriteLine($"{new string('-', 20)} checking population changes {new string('-', 20)}");
            Console.WriteLine($"Old {firstTown.Name} population: {firstTown.Population}");
            Console.WriteLine("Add population by 25500");
            var newPopulation = firstTown + 25500;
            Console.WriteLine($"New {firstTown.Name} population: {newPopulation.Population}");
            Console.WriteLine("Subtract population by 31450");
            var subPopulation = newPopulation - 31450;
            Console.WriteLine($"New {firstTown.Name} population: {subPopulation.Population}\n");
            #endregion

            #region comparison operators
            Console.WriteLine($"{new string('-', 20)} checking comparison operators {new string('-', 20)}");
            Console.WriteLine($"Is {secondTown.Name} population == {firstTown.Name} population: {secondTown == firstTown}");
            Console.WriteLine($"{firstTown.Name} population != {secondTown.Name} population: {firstTown != secondTown}\n");
            Console.WriteLine($"Is {secondTown.Name} population > than {firstTown.Name}: {secondTown > firstTown}");
            Console.WriteLine($"Is {firstTown.Name} population > than {secondTown.Name}: {firstTown > secondTown}");
            #endregion
        }
    }
}
