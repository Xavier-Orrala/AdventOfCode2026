using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026
{
    public class ReadTextFile
    {
        // Read Text File Numbers
        public void CountMostIDOcurrences(string filePath)
        { 
            var idCounts = new Dictionary<string, int>(); // Create a dictionary to store the count of each ID
            var top3IdsTotal = 1;

            try
            {
                foreach(string line in File.ReadLines(filePath))
                {
                    foreach (Match match in Regex.Matches(line, @"\b\d+\b"))
                    {
                        string id = match.Value;
                        idCounts[id] = idCounts.GetValueOrDefault(id) + 1;
                    }
                }
                var top3Ids = idCounts.OrderByDescending(kvp => kvp.Value).Take(3).ToList(); // Get the top 3 IDs with the highest counts
                for (int i = 0; i < top3Ids.Count; i++)
                {
                    Console.WriteLine($"ID: {top3Ids[i].Key}, Count: {top3Ids[i].Value}");
                    top3IdsTotal *= int.Parse(top3Ids[i].Key); // Multiply the counts of the top 3 IDs
                }
                Console.WriteLine($"Total of top 3 IDs: {top3IdsTotal}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void CountLeastIDOcurrences(string filePath)
        { 
            var idCounts = new Dictionary<string, int>(); // Create a dictionary to store the count of each ID
            var least3IdsTotal = 1;
            try
            {
                foreach(string line in File.ReadLines(filePath))
                {
                    foreach (Match match in Regex.Matches(line, @"\b\d+\b"))
                    {
                        string id = match.Value;
                        idCounts[id] = idCounts.GetValueOrDefault(id) + 1;
                    }
                }
                var least3Ids = idCounts.OrderBy(kvp => kvp.Value).Take(3).ToList(); // Get the least 3 IDs with the lowest counts
                for (int i = 0; i < least3Ids.Count; i++)
                {
                    Console.WriteLine($"ID: {least3Ids[i].Key}, Count: {least3Ids[i].Value}");
                    least3IdsTotal *= int.Parse(least3Ids[i].Key); // Multiply the counts of the least 3 IDs
                }
                Console.WriteLine($"Total of least 3 IDs: {least3IdsTotal}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void ReadRobotInstructions(string filePath)
        {
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    int totalDistanceTraveled = 0; int maxDistanceTraveled = 6;
                    char start = 'r';
                    int charCode; int distanceDifference;
                    char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
                    while ((charCode = reader.Read()) != -1)
                    {
                        // Process each character of the robot instructions
                        char currentChar = (char)charCode;
                        if(currentChar == start)
                        {
                            totalDistanceTraveled +=  maxDistanceTraveled;   
                        }
                        else
                        {
                            int startIndex = Array.IndexOf(waypoints, start);
                            int currentIndex = Array.IndexOf(waypoints, currentChar);
                            distanceDifference = (currentIndex - startIndex + waypoints.Length) % waypoints.Length;
                            totalDistanceTraveled += distanceDifference;
                        }
                        start = currentChar;
                    }
                    Console.WriteLine($"Total Distance Traveled: {totalDistanceTraveled}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

     
    }
}
