module Day18

open System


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

let surfaceAreaOfScannedDroplets (input: string) = //64 4244
    input.Split(Environment.NewLine)
    |> Seq.map _.Split(',')
    |> Seq.collect (fun x -> cubeSides (int x[0]) (int x[1]) (int x[2]))
    |> Seq.countBy (fun x -> x)
    |> Seq.filter (fun (_, c) -> c = 1)
    |> Seq.length

let exteriorSurfaceOfLavaDroplets (input: string) = 
    10