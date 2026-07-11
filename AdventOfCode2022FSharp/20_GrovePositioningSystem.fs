module Day20

open System

let private mixing (file: int array) = 
    let result  =  Array.copy file
    let fileLen = Array.length file
    printfn "in - %A" result
    
    for shift in file do
        let i = result |> Array.findIndex ((=) shift)
        let j =
            if shift >= 0 then
                if shift + i >= fileLen then
                    let d, r = Math.DivRem(shift + i, fileLen)
                    (d + r) % fileLen
                else
                    shift + i
            else
                if shift + i <= 0 then
                    let d, r = Math.DivRem(shift + i, fileLen)
                    ((d + r - 1) % fileLen) + fileLen
                else
                    shift + i

        if i = j then
            ()
        elif i < j  then 
            for k in i..j - 1 do
                let vk = result[k]
                result[k] <- result[k + 1]
                result[k + 1] <- vk
                //printfn "%i - %i (i %i,j %i) -> %A" shift k i j result
        else
            for k in i..(-1)..(j + 1)  do   
                let vk = result[k]
                result[k] <- result[k - 1]
                result[k - 1] <- vk
                //printfn "%i - %i (i %i,j %i) -> %A" shift k i j result
        
        //printfn "%2i - %A" shift result
        printfn "%2i - (i %i | j %i)" shift i j
    
    result

let private mixing_old (file: int array) = 
    let result  =  Array.copy file
    let fileLen = Array.length file
    printfn "in - %A" result
    
    for shift in file do
        if shift = 0 then
            ()
        elif shift > 0 then
            let i = result |> Array.findIndex ((=) shift)
            for j in i..i + shift - 1 do
                let k = j % fileLen
                if k + 1 = fileLen then
                    let vk = result[k]
                    for l in fileLen - 2..(-1)..0 do
                        result[l + 1] <- result[l]
                    result[0] <- vk 
                else
                    let vk = result[k]
                    result[k] <- result[k + 1]
                    result[k + 1] <- vk
            printfn "%i - %A" shift result
        else
            let i = result |> Array.findIndex ((=) shift)
            for j in i..(-1)..i + shift do
                let k = (j % fileLen + fileLen) % fileLen
                if k = 0 then
                    let vk = result[k]
                    for l in 1..fileLen - 1 do
                        result[l - 1] <- result[l] 
                    result[fileLen - 1] <- vk
                else
                    let vk = result[k]
                    result[k] <- result[k - 1]
                    result[k - 1] <- vk
            printfn "%i - %A" shift result
  
    result

let private nthAfterZero (nth: int) (file: int array) =
    let zeroIndex = file |> Array.findIndex ((=) 0)
    
    let nth = (zeroIndex + nth) % Array.length file
    printfn "nth %i" file[nth]
    file[nth]

let sumGroveCoordinates (input: string) = // 3 too low 7343 9238 9241
    input.Split(Environment.NewLine)
    |> Array.map int
    |> mixing
    |> fun mixed -> 
        nthAfterZero 1000 mixed 
        + nthAfterZero 2000 mixed 
        + nthAfterZero 3000 mixed