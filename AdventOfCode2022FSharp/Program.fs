module AdventOfCode2022FSharp

open System.IO

//printfn "%A" (Day18.surfaceAreaOfScannedDroplets ("""1,1,12,1,1"""))
//printfn "%A" (Day18.surfaceAreaOfScannedDroplets (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day18\input_test.txt"))
//printfn "%A" (Day18.surfaceAreaOfScannedDroplets (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day18\input.txt"))
printfn "%A" (Day18.exteriorSurfaceOfLavaDroplets (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day18\input_test.txt"))
printfn "%A" (Day18.exteriorSurfaceOfLavaDroplets (File.ReadAllText @"D:\VisualStudio\AdventOfCode\AdventOfCode2022\Day18\input.txt"))