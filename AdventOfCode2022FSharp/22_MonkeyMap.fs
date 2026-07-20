module Day22

open System

type private Rotation =
    |CW
    |CCW

type private Move =
    | Steps of int
    | Rotate of Rotation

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
    