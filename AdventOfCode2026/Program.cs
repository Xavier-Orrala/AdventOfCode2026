using AdventOfCode2026;

// Day 1 - 12/01/2026 Puzzle 1 - Count ID Occurrences in Text File
var idCounter = new ReadTextFile();
var filePath = Path.Combine(AppContext.BaseDirectory, "AdventOfCode_Input_12012026.txt");
idCounter.CountMostIDOcurrences(filePath);
idCounter.CountLeastIDOcurrences(filePath);

// Day 2 - 12/02/2026 Puzzle 1 - Robot Instructions
var robotPath = new ReadTextFile();
var robotInstructions = Path.Combine(AppContext.BaseDirectory, "AdventOfCode_Input_12022026.txt");
robotPath.ReadRobotInstructions(robotInstructions);