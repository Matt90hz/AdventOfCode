module Day17

open System

type Position = { X: int; Y: int }

type Rock =
    | Horiz
    | Vert
    | Cross
    | Cube
    | Leg

type Dir =
    | Lx
    | Rx
    | Up
    | Dw

let (|Coordinates|) (rock: Rock) =
    match rock with
    | Vert -> [ { X = 2; Y = 3 }; { X = 2; Y = 2 }; { X = 2; Y = 1 }; { X = 2; Y = 0 } ]
    | Horiz -> [ { X = 2; Y = 0 }; { X = 3; Y = 0 }; { X = 4; Y = 0 }; { X = 5; Y = 0 } ]
    | Cube -> [ { X = 2; Y = 0 }; { X = 2; Y = 1 }; { X = 3; Y = 0 }; { X = 3; Y = 1 } ]
    | Cross ->
        [ { X = 2; Y = 1 }
          { X = 3; Y = 1 }
          { X = 4; Y = 1 }
          { X = 3; Y = 0 }
          { X = 3; Y = 2 } ]
    | Leg ->
        [ { X = 2; Y = 0 }
          { X = 3; Y = 0 }
          { X = 4; Y = 0 }
          { X = 4; Y = 1 }
          { X = 4; Y = 2 } ]

let shift (dir: Dir) (steps: int) (postion: Position) =
    match dir with
    | Lx -> { postion with X = postion.X - steps }
    | Rx -> { postion with X = postion.X + steps }
    | Up -> { postion with Y = postion.Y + steps }
    | Dw -> { postion with Y = postion.Y - steps }

let cycle (items: 'a array) =
    Seq.initInfinite (fun i -> items[i % items.Length])

let next (items: 'a seq) =
    let enumerator = items.GetEnumerator()

    fun () ->
        enumerator.MoveNext() |> ignore
        enumerator.Current

let printTower (tower: Position Set) =
    if tower |> Set.isEmpty then
        ()
    else
        let h =
            if Set.isEmpty tower then
                0
            else
                tower |> Seq.map (fun x -> x.Y) |> Seq.max

        let array = Array.init h (fun _ -> Array.create 7 '.')
        tower |> Seq.iter (fun x -> array[x.Y][x.X] <- '#')
        array |> Seq.map (fun x -> new String(x)) |> Seq.rev |> Seq.iter (printfn "%s")

let rocksTowerHeight input = //3068 3206 //1514285714288 1602881844347

    let mutable memo = Map.empty
    let mutable jetIndex = 0
    let mutable rockIndex = 0
    let mutable crest = [| 0; 0; 0; 0; 0; 0; 0 |]

    let jetArray = input |> Seq.map (fun x -> if x = '<' then Lx else Rx) |> Seq.toArray

    let jets = jetArray |> cycle |> next

    let dropRock (tower: Position Set) (Coordinates rock: Rock) =

        let (|Settled|_|) (coordinates: Position list) =
            coordinates |> List.exists (fun c -> c.Y = -1 || tower |> Set.contains c)

        let (|Stuck|_|) (coordinates: Position list) =
            coordinates
            |> List.exists (fun c -> c.X = 7 || c.X = -1 || tower |> Set.contains c)

        let move (coordinates: Position list) =
            jetIndex <- jetIndex + 1

            match coordinates |> List.map (shift (jets ()) 1) with
            | Stuck -> coordinates
            | next -> next

        let drop (coordinates: Position list) =
            match coordinates |> List.map (shift Dir.Dw 1) with
            | Settled -> None
            | next -> Some next

        let rec fall (coordinates: Position list) =
            let moved = move coordinates
            let dropped = drop moved

            match dropped with
            | Some x -> fall x
            | None -> moved

        rockIndex <- rockIndex + 1

        rock
        |> List.map (shift Dir.Up (Array.max crest + 3))
        |> fall
        |> fun fallen ->
            fallen |> List.iter (fun x -> crest[x.X] <- max (x.Y + 1) crest[x.X])
            fallen
        |> List.fold (fun t x -> Set.add x t) tower

    [| Horiz; Cross; Leg; Vert; Cube |]
    |> cycle
    |> Seq.take 5000
    |> Seq.scan dropRock Set.empty
    |> Seq.find (fun _ ->
        let height = Array.max crest
        let baseLine = Array.min crest

        let mem =
            jetIndex % jetArray.Length, rockIndex % 5, crest |> Array.map (fun x -> x - baseLine)

        if memo |> Map.containsKey mem then
            true
        else
            memo <- memo |> Map.add mem (height, int64 rockIndex)
            false)
    |> fun _ ->
        let baseLine = Array.min crest

        let mem =
            jetIndex % jetArray.Length, rockIndex % 5, crest |> Array.map (fun x -> x - baseLine)

        let prevh, prevr = memo[mem]
        let currh = Array.max crest
        let currr = rockIndex

        let repeted, excidingRocks =
            Math.DivRem(1_000_000_000_000L - int64 prevr, int64 currr - int64 prevr)

        let excideingHeight, _ =
            memo.Values |> Seq.find (fun (_, r') -> r' = prevr + excidingRocks)

        repeted * (int64 currh - int64 prevh) + int64 excideingHeight
