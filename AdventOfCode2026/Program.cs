using AdventOfCode2026;

// Day 1
/*
 * Console.WriteLine("Day 1 - 12/01/2026 Puzzles");
var idCounter = new ReadTextFile();
var filePath = Path.Combine(AppContext.BaseDirectory, "AdventOfCode_Input_12012026.txt");
idCounter.CountMostIDOcurrences(filePath);
idCounter.CountLeastIDOcurrences(filePath);
*/

// Day 2
Console.WriteLine("Day 2 - 12/02/2026 Puzzles");
var robotPath = new ReadTextFile();
var robotInstructions = Path.Combine(AppContext.BaseDirectory, "AdventOfCode_Input_12022026.txt");
robotPath.ReadRobotInstructionsFromFile(robotInstructions);
robotPath.RobotInstructionsByDistanceTraveled(robotInstructions);