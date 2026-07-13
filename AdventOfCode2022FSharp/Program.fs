module AdventOfCode2022FSharp

open System.IO

printfn "%A" (Day20.sumGroveCoordinates(File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day20\input_test.txt"))
printfn "%A" (Day20.sumGroveCoordinates (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day20\input.txt"))

printfn "%A" (Day20.sumGroveCoordinatesWithDecryptionKey(File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day20\input_test.txt"))
printfn "%A" (Day20.sumGroveCoordinatesWithDecryptionKey(File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day20\input.txt"))
