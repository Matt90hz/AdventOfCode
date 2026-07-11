module Day20

open System

let private mixing (file: int array) =
    let result = file |> Array.mapi (fun originalIndex value -> originalIndex, value) |> ResizeArray

    for originalIndex in 0..file.Length - 1 do
        let currentIndex = result |> Seq.findIndex (fun (index, _) -> index = originalIndex)
        let item = result[currentIndex]
        result.RemoveAt currentIndex

        let insertionIndex = ((currentIndex + snd item) % result.Count + result.Count) % result.Count
        result.Insert(insertionIndex, item)
        
    result |> Seq.map snd |> Array.ofSeq

let private nthAfterZero (nth: int) (file: int array) =
    let zeroIndex = file |> Array.findIndex ((=) 0)
    
    let nth = (zeroIndex + nth) % Array.length file
    printfn "nth %i" file[nth]
    file[nth]

let sumGroveCoordinates (input: string) = // 3 9687
    input.Split(Environment.NewLine)
    |> Array.map int
    |> mixing
    |> fun mixed -> 
        nthAfterZero 1000 mixed 
        + nthAfterZero 2000 mixed 
        + nthAfterZero 3000 mixed