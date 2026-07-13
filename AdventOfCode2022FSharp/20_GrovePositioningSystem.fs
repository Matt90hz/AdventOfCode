module Day20

open System


let private mixing (times: int) (file: int64 array)  =
    let result = file |> Array.mapi (fun originalIndex value -> originalIndex, value) |> ResizeArray
    let fileLen = int64 file.Length - 1L

    for _ in 1..times do
        for originalIndex in 0..file.Length - 1 do
            let currentIndex = result |> Seq.findIndex (fun (index, _) -> index = originalIndex)
            let item = result[currentIndex]
            result.RemoveAt currentIndex

            let insertionIndex = ((int64 currentIndex + snd item) % fileLen + fileLen) % fileLen
            result.Insert(int insertionIndex, item)
        
    result |> Seq.map snd |> Array.ofSeq

let private nthAfterZero (nth: int) (file: int64 array) =
    let zeroIndex = file |> Array.findIndex ((=) 0)
    let idx = (zeroIndex + nth) % Array.length file

    file[idx]


let sumGroveCoordinates (input: string) = // 3 9687
    input.Split(Environment.NewLine)
    |> Array.map int64
    |> mixing 1
    |> fun mixed -> 
        nthAfterZero 1000 mixed 
        + nthAfterZero 2000 mixed 
        + nthAfterZero 3000 mixed

let sumGroveCoordinatesWithDecryptionKey (input: string) = // 1623178306 1338310513297
    input.Split(Environment.NewLine)
    |> Array.map (fun x -> int64 x  * 811589153L)
    |> mixing 10
    |> fun mixed -> 
        nthAfterZero 1000 mixed 
        + nthAfterZero 2000 mixed 
        + nthAfterZero 3000 mixed