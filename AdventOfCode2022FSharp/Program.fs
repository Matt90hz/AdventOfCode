module AdventOfCode2022FSharp

open System.IO

//printfn "%A" (Day22.finalPassword(File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day22\input_test.txt"))
//printfn "%A" (Day22.finalPassword(File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day22\input.txt"))

printfn "%A" (Day22.cubePassword (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day22\input_test.txt"))
printfn "%A" (Day22.cubePassword (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day22\input.txt"))