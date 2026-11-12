module Day22

open System

type private Rotation =
    |CW
    |CCW

type private Move =
    | Steps of int
    | Rotate of Rotation

type private Vector = int * int * int

type private Face =
    { BlockRow: int
      BlockCol: int
      Right: Vector
      Down: Vector
      Normal: Vector }

type Tile =
    | Space of int * int
    | Rock of int * int
    | Out of int * int

type Dir = 
    | Up
    | Dw
    | Rx
    | Lx

let private moves (input: string) =
    let steps = 
        input
        |> String.map (fun x -> if Char.IsLetter x then ';' else x)
        |> _.Split(';')
        |> Array.map (int >> Move.Steps)

    let rotations =
        input
        |> Seq.filter Char.IsLetter
        |> Seq.map (function | 'R' -> Move.Rotate Rotation.CW | _ -> Move.Rotate Rotation.CCW)

    Seq.map2 (fun s r -> [s; r]) steps rotations
    |> Seq.collect (fun x -> x)
    |> List.ofSeq
    |> fun x -> List.append x [Array.last steps]

let private parseTile =
    function
    | '#' -> Rock
    | '.' -> Space
    | _ -> Out

let private (|Space|Rock|Out|) = 
    function
    | '#' -> Rock
    | '.' -> Space
    | _ -> Out

let private rotate rotation direction =
    match direction with
    | Up -> match rotation with | CW -> Rx | CCW -> Lx
    | Dw -> match rotation with | CW -> Lx | CCW -> Rx
    | Lx -> match rotation with | CW -> Up | CCW -> Dw
    | Rx -> match rotation with | CW -> Dw | CCW -> Up

let private tryGet (x, y) (map: char array2d) = 
    try map[x, y] with | _ -> ' ' 

let private isIn (x, y) (map: char array2d) =
    match tryGet (x, y) map with 
    | Out -> false 
    | _ -> true

let private move (x, y) d map =
    let (x', y') =
        match d with
        | Up -> (x - 1, y)
        | Dw -> (x + 1, y)
        | Lx -> (x, y - 1)
        | Rx -> (x, y + 1)

    match tryGet (x', y') map with
    | Space -> (x', y')
    | Rock -> (x, y)
    | Out -> 
        match d with
        | Up -> seq { x..Int32.MaxValue } |> Seq.takeWhile (fun xt -> isIn (xt, y) map) |> Seq.last |> fun xf -> match map[xf, y] with Rock -> x, y | _ -> xf, y
        | Dw -> seq { x..(-1)..(-1) } |> Seq.takeWhile (fun xt -> isIn (xt, y) map) |> Seq.last |> fun xf -> match map[xf, y] with Rock -> x, y | _ -> xf, y
        | Lx -> seq { y..Int32.MaxValue } |> Seq.takeWhile (fun yt -> isIn (x, yt) map) |> Seq.last |> fun yf -> match map[x, yf] with Rock -> x, y | _ -> x, yf
        | Rx -> seq { y..(-1)..(-1) } |> Seq.takeWhile (fun yt -> isIn (x, yt) map) |> Seq.last |> fun yf -> match map[x, yf] with Rock -> x, y | _ -> x, yf

let private directionScore =
    function
    | Rx -> 0
    | Dw -> 1
    | Lx -> 2
    | Up -> 3

let finalPassword (input: string) = // 6032 65368
    let lines = input.Split(Environment.NewLine, StringSplitOptions.None)
    let moves = lines |> Array.last |> moves
    let mapRows = Array.length lines - 2
    let mapCols = lines[..mapRows] |> Seq.map _.Length |> Seq.max
    let map = Array2D.init mapRows mapCols (fun i j -> try lines[i][j]  with | _ -> ' ')
    let start = 0, map[0,*] |> Array.findIndex (function | Space -> true | _ -> false), Dir.Rx
    
    moves 
    |> Seq.fold 
        (fun (x, y, d) m ->
            match m with
            | Rotate rotation  -> x, y, rotate rotation d
            | Steps s -> seq { 1..s } |> Seq.fold (fun (x, y) _ -> move (x, y) d map) (x, y) |> fun (x, y) -> x, y, d) 
        start
    |> fun (x, y, d) -> 1000 * (x + 1) + 4 * (y + 1) + directionScore d

let private cubicMove (x, y, d) (map: char array2d) =
    let (x', y') =
        match d with
        | Up -> (x - 1, y)
        | Dw -> (x + 1, y)
        | Lx -> (x, y - 1)
        | Rx -> (x, y + 1)

    match tryGet (x', y') map with
    | Space -> x', y', d
    | Rock -> x, y, d
    | Out ->
        let negate (a, b, c) = -a, -b, -c
        let tileCount = map |> Seq.cast<char> |> Seq.filter (fun tile -> tile <> ' ') |> Seq.length
        let faceSize = int (sqrt (float (tileCount / 6)))
        let blockRows = (map.GetLength(0) - 1) / faceSize
        let blockCols = (map.GetLength(1) - 1) / faceSize
        let faceBlocks =
            [ for blockRow in 0 .. blockRows do
                  for blockCol in 0 .. blockCols do
                      if map[blockRow * faceSize, blockCol * faceSize] <> ' ' then
                          yield blockRow, blockCol ]

        let faces = System.Collections.Generic.Dictionary<int * int, Face>()
        let firstRow, firstCol = List.head faceBlocks
        faces.Add(
            (firstRow, firstCol),
            { BlockRow = firstRow
              BlockCol = firstCol
              Right = (1, 0, 0)
              Down = (0, 1, 0)
              Normal = (0, 0, 1) })

        let pending = System.Collections.Generic.Queue<int * int>()
        pending.Enqueue((firstRow, firstCol))

        while pending.Count > 0 do
            let blockRow, blockCol = pending.Dequeue()
            let face = faces[(blockRow, blockCol)]
            let neighbors =
                [ (Up, -1, 0); (Dw, 1, 0); (Lx, 0, -1); (Rx, 0, 1) ]

            for direction, rowDelta, colDelta in neighbors do
                let neighbor = blockRow + rowDelta, blockCol + colDelta

                if List.contains neighbor faceBlocks && not (faces.ContainsKey neighbor) then
                    let neighborFace =
                        match direction with
                        | Up ->
                            { face with
                                BlockRow = fst neighbor
                                BlockCol = snd neighbor
                                Down = face.Normal
                                Normal = negate face.Down }
                        | Dw ->
                            { face with
                                BlockRow = fst neighbor
                                BlockCol = snd neighbor
                                Down = negate face.Normal
                                Normal = face.Down }
                        | Lx ->
                            { face with
                                BlockRow = fst neighbor
                                BlockCol = snd neighbor
                                Right = face.Normal
                                Normal = negate face.Right }
                        | Rx ->
                            { face with
                                BlockRow = fst neighbor
                                BlockCol = snd neighbor
                                Right = negate face.Normal
                                Normal = face.Right }

                    faces.Add(neighbor, neighborFace)
                    pending.Enqueue neighbor

        let currentFace = faces[(x / faceSize, y / faceSize)]
        let edgeNormal =
            match d with
            | Up -> negate currentFace.Down
            | Dw -> currentFace.Down
            | Lx -> negate currentFace.Right
            | Rx -> currentFace.Right

        let destinationFace = faces.Values |> Seq.find (fun face -> face.Normal = edgeNormal)
        let newWorldDirection = negate currentFace.Normal
        let newDirection =
            if newWorldDirection = destinationFace.Right then Rx
            elif newWorldDirection = negate destinationFace.Right then Lx
            elif newWorldDirection = destinationFace.Down then Dw
            elif newWorldDirection = negate destinationFace.Down then Up
            else failwith "Could not determine direction after crossing cube edge."

        let edgePosition, sourceTangent =
            match d with
            | Up
            | Dw -> y % faceSize, currentFace.Right
            | Lx
            | Rx -> x % faceSize, currentFace.Down

        let destinationTangent =
            match newDirection with
            | Up
            | Dw -> destinationFace.Right
            | Lx
            | Rx -> destinationFace.Down

        let destinationEdgePosition =
            if sourceTangent = destinationTangent then edgePosition
            elif sourceTangent = negate destinationTangent then faceSize - 1 - edgePosition
            else failwith "Could not align cube edge coordinates."

        let localRow, localCol =
            match newDirection with
            | Up -> faceSize - 1, destinationEdgePosition
            | Dw -> 0, destinationEdgePosition
            | Lx -> destinationEdgePosition, faceSize - 1
            | Rx -> destinationEdgePosition, 0

        let destinationRow = destinationFace.BlockRow * faceSize + localRow
        let destinationCol = destinationFace.BlockCol * faceSize + localCol

        match tryGet (destinationRow, destinationCol) map with
        | Space -> destinationRow, destinationCol, newDirection
        | Rock -> x, y, d
        | Out -> failwith "Cube edge mapped to a location outside the board."

let cubePassword (input: string) = 
    let lines = input.Split(Environment.NewLine, StringSplitOptions.None)
    let moves = lines |> Array.last |> moves
    let mapRows = Array.length lines - 2
    let mapCols = lines[..mapRows] |> Seq.map _.Length |> Seq.max
    let map = Array2D.init mapRows mapCols (fun i j -> try lines[i][j]  with | _ -> ' ')
    let start = 0, map[0,*] |> Array.findIndex (function | Space -> true | _ -> false), Dir.Rx
    
    moves 
    |> Seq.fold 
        (fun (x, y, d) m ->
            match m with
            | Rotate rotation  -> x, y, rotate rotation d
            | Steps s -> seq { 1..s } |> Seq.fold (fun m _ -> cubicMove m map) (x, y, d)) 
        start
    |> fun (x, y, d) -> 1000 * (x + 1) + 4 * (y + 1) + directionScore d