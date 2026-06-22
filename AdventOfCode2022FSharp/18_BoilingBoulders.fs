module Day18

open System

let private cubeEdges x y z = [
    x, y, z
    x + 1, y, z
    x, y + 1, z
    x + 1, y + 1, z
    x, y, z + 1
    x + 1, y, z + 1
    x, y + 1, z + 1
    x + 1, y + 1, z + 1
]

let private cubeSides x y z =
    let front = [
        x, y, z
        x + 1, y, z
        x + 1, y + 1, z
        x, y + 1, z
    ]

    let left = [
        x, y, z
        x, y, z + 1
        x, y + 1, z + 1
        x, y + 1, z
    ]

    let bottom = [
        x, y, z
        x + 1, y, z
        x + 1, y, z + 1
        x, y, z + 1
    ]

    let rear = front |> List.map (fun (x, y, z) -> x, y, z + 1)
    let right = left |> List.map (fun (x, y, z) -> x + 1, y, z)
    let top = bottom |> List.map (fun (x, y, z) -> x, y + 1, z)
    
    [front; rear; left; right; top; bottom]

let surfaceAreaOfScannedDroplets (input: string) = // 64 4244
    input.Split(Environment.NewLine)
    |> Seq.map _.Split(',')
    |> Seq.collect (fun x -> cubeSides (int x[0]) (int x[1]) (int x[2]))
    |> Seq.countBy (fun x -> x)
    |> Seq.filter (fun (_, c) -> c = 1)
    |> Seq.length

let exteriorSurfaceOfLavaDroplets (input: string) = // 58 2460
    let allCubes =
        input.Split(Environment.NewLine)
        |> Seq.map _.Split(',')
        |> Seq.map (fun x -> cubeSides (int x[0]) (int x[1]) (int x[2]))

    let allCubes = 
        input.Split(Environment.NewLine)
        |> Seq.map _.Split(',')
        |> Seq.map (fun x -> cubeEdges (int x[0]) (int x[1]) (int x[2]))
        |> Set.ofSeq

    let allCorners =
        input.Split(Environment.NewLine)
        |> Seq.map _.Split(',')
        |> Seq.map (fun x -> int x[0], int x[1], int x[2])
        |> Set.ofSeq

    let x_max = allCorners |> Seq.map (fun (x, _, _) -> x) |> Seq.max |> (+) 5
    let y_max = allCorners |> Seq.map (fun (_, y, _) -> y) |> Seq.max |> (+) 5
    let z_max = allCorners |> Seq.map (fun (_, _, z) -> z) |> Seq.max |> (+) 5

    let mutable cornersToExplore = [0, 0, 0]
    let mutable cornersExplored = Set.empty

    while List.isEmpty cornersToExplore |> not do
        let current = List.head cornersToExplore
        cornersToExplore <- List.tail cornersToExplore

        if cornersExplored |> Set.contains current |> not && allCorners |> Set.contains current |> not then
            cornersExplored <- cornersExplored |> Set.add current

            let x, y, z = current

            if x >= 0 then cornersToExplore <- (x - 1, y, z) :: cornersToExplore
            if y >= 0 then cornersToExplore <- (x, y - 1, z) :: cornersToExplore
            if z >= 0 then cornersToExplore <- (x, y, z - 1) :: cornersToExplore

            if x < x_max then cornersToExplore <- (x + 1, y, z) :: cornersToExplore
            if y < y_max then cornersToExplore <- (x, y + 1, z) :: cornersToExplore
            if z < z_max then cornersToExplore <- (x, y, z + 1) :: cornersToExplore

    let surroundings = 
        cornersExplored 
        |> Seq.collect (fun (x, y, z) -> cubeSides x y z)
        |> Set.ofSeq

    let inners = 
        allCorners 
        |> Seq.collect (fun (x, y, z) -> cubeSides x y z) 
        //|> Seq.countBy (fun x -> x)
        //|> Seq.filter (fun (_, c) -> c = 1) 
        //|> Seq.map (fun (x, _) -> x) 
        |> Set.ofSeq
    
    //cornersExplored
    //|> Seq.iter (printfn "%A")

    //printfn "%A" (x_max, y_max, z_max, x_max * y_max * z_max)
    //printfn "%A" (cornersExplored |> Set.count)
    //printfn "%A" (surroundings |> Set.count)
    //printfn "%A" (inners |> Set.count)

    surroundings
    |> Set.intersect inners
    |> Set.count
    
    
    