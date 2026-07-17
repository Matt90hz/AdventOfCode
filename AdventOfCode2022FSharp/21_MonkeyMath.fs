module Day21

open System

type Job =
    | Yell of number: int64
    | Calc of mokey: string * monkey': string * opration: (int64 -> int64 -> int64)

let private monkeysJobs (input: string) =
    input.Split(Environment.NewLine)
    |> Array.map (fun line -> 
        let keyValueSplit = line.Split(':')
        let key = keyValueSplit[0]
        let value =
            match keyValueSplit[1] with
            | value when value |> String.exists ((=) '+') -> 
                let keys = value.Split('+')
                Calc(keys[0].Trim(), keys[1].Trim(), (+))
            | value when value |> String.exists ((=) '-') -> 
                let keys = value.Split('-')
                Calc(keys[0].Trim(), keys[1].Trim(), (-))
            | value when value |> String.exists ((=) '*') -> 
                let keys = value.Split('*')
                Calc(keys[0].Trim(), keys[1].Trim(), (*))
            | value when value |> String.exists ((=) '/') -> 
                let keys = value.Split('/')
                Calc(keys[0].Trim(), keys[1].Trim(), (/))
            | value -> Yell(int64 value)

        key, value)
    |> Map.ofArray

let rec private yelled (monkey: string) (jobs: Map<string, Job>) =
    match jobs[monkey] with
    | Yell x -> x
    | Calc(m, m', op) -> op (yelled m jobs) (yelled m' jobs)

let rec private yelledByHumn (monkey: string) (jobs: Map<string, Job>) : int64 -> int64 =
    match jobs[monkey] with
    | Yell x -> fun _ -> x
    | Calc(m, m', op) ->
        if m = "humn" then
            fun x -> op x (yelledByHumn m' jobs x)  
        elif m' = "humn" then
            fun x -> op (yelledByHumn m jobs x)  x
        else
            let a = yelledByHumn m jobs
            let b = yelledByHumn m' jobs
            fun x -> op (a x) (b x)

let rootNumber input = // 152 142707821472432
    input
    |> monkeysJobs
    |> yelled "root"

let humnYellNumber input = // 301 3587647562851
    let mj = monkeysJobs input

    let m, m' = 
        match mj["root"] with
        | Calc(m, m', _) -> m, m'
        | Yell _ -> raise (Exception "Wrong inputs") 

    let f = yelledByHumn m mj
    let f' = yelledByHumn m' mj

    let isCovariant = f 0L < f' 10L

    //printfn "%s" m
    //printfn "%s" m'

    let mutable continueLooping = true
    let mutable i = 0L
    let mutable j = 411761267864293915L // arbitrary to avoid overflow

    while continueLooping do
        let x = (i + j) / 2L
        let a = f x
        let b = f' x

        printfn "%i -> %i - %i" x a b

        if a = b then
            continueLooping <- false
        elif isCovariant then
            if a < b then
                i <- x
            else
                j <- x
        else
            if a < b then
                j <- x
            else
                i <- x

    (i + j) / 2L




        //seq { 0L..Int64.MaxValue }
        //|> Seq.find (fun x -> 
        //    let a = f x
        //    let b = f' x 

        //    printfn "%i -> %i - %i" x a b

        //    a = b)