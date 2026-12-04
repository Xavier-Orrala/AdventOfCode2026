using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection.PortableExecutable;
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
        public void ReadRobotInstructions(string instructions)
        {
            int totalDistanceTraveled = 0;
            char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
            char currentPosition = 'r';

            foreach (char instruction in instructions)
            {
                if (char.IsWhiteSpace(instruction))
                {
                    continue;
                }

                int distance = GetForwardDistance(currentPosition, instruction, waypoints);
                totalDistanceTraveled += distance == 0 ? waypoints.Length : distance;
                currentPosition = instruction;
            }

            Console.WriteLine($"Total Distance Traveled: {totalDistanceTraveled}");
        }

        public void ReadRobotInstructionsFromFile(string filePath)
        {
            try
            {
                ReadRobotInstructions(File.ReadAllText(filePath));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void RobotInstructionsByDistanceTraveled(string filePath)
        {
            try
            {
                char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
                var remainingInstructions = waypoints.ToDictionary(waypoint => waypoint, _ => 0);

                foreach (char instruction in File.ReadAllText(filePath))
                {
                    if (char.IsWhiteSpace(instruction))
                    {
                        continue;
                    }

                    if (!remainingInstructions.ContainsKey(instruction))
                    {
                        throw new ArgumentException($"Invalid robot instruction: '{instruction}'.");
                    }

                    remainingInstructions[instruction]++;
                }

                var rearrangedInstructions = new System.Text.StringBuilder();
                int instructionCount = remainingInstructions.Values.Sum();
                int currentIndex = Array.IndexOf(waypoints, 'r');

                while (rearrangedInstructions.Length < instructionCount)
                {
                    for (int distance = waypoints.Length; distance >= 1; distance--)
                    {
                        int nextIndex = (currentIndex + distance) % waypoints.Length;
                        char nextInstruction = waypoints[nextIndex];
                        if (remainingInstructions[nextInstruction] == 0)
                        {
                            continue;
                        }

                        rearrangedInstructions.Append(nextInstruction);
                        remainingInstructions[nextInstruction]--;
                        currentIndex = nextIndex;
                        break;
                    }
                }

                string newInstructionSet = rearrangedInstructions.ToString();
                ReadRobotInstructions(newInstructionSet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static int GetForwardDistance(char start, char destination, char[] waypoints)
        {
            int startIndex = Array.IndexOf(waypoints, start);
            int destinationIndex = Array.IndexOf(waypoints, destination);
            if (startIndex < 0 || destinationIndex < 0)
            {
                throw new ArgumentException($"Invalid robot instruction: '{destination}'.");
            }

            return (destinationIndex - startIndex + waypoints.Length) % waypoints.Length;
        }


    }
}
