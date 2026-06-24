module Day19

[<Measure>] type ore
[<Measure>] type clay
[<Measure>] type obsidian
[<Measure>] type geode
[<Measure>] type robot

type Blueprint = {
    Id: int
    OreRobotCost: int<ore>
    ClayRobotCost: int<ore>
    ObsidianRobotCost: int<ore> * int<clay>
    GeodeRobotCost: int<ore> * int<obsidian>
}

open System
open System.Text.RegularExpressions

let private parseBlueprintLine (line: string) : Blueprint =
    let pattern =
        "^Blueprint\s+(\d+): Each ore robot costs (\d+) ore\. Each clay robot costs (\d+) ore\. Each obsidian robot costs (\d+) ore and (\d+) clay\. Each geode robot costs (\d+) ore and (\d+) obsidian\.$"

    let m = Regex.Match(line.Trim(), pattern)
    if not m.Success then
        failwithf "Invalid blueprint line: '%s'" line

    let id = int m.Groups.[1].Value
    let oreCost = int m.Groups.[2].Value |> LanguagePrimitives.Int32WithMeasure<ore>
    let clayCost = int m.Groups.[3].Value |> LanguagePrimitives.Int32WithMeasure<ore>
    let obsOre = int m.Groups.[4].Value |> LanguagePrimitives.Int32WithMeasure<ore>
    let obsClay = int m.Groups.[5].Value |> LanguagePrimitives.Int32WithMeasure<clay>
    let geodeOre = int m.Groups.[6].Value |> LanguagePrimitives.Int32WithMeasure<ore>
    let geodeObsidian = int m.Groups.[7].Value |> LanguagePrimitives.Int32WithMeasure<obsidian>

    {
        Id = id
        OreRobotCost = oreCost
        ClayRobotCost = clayCost
        ObsidianRobotCost = (obsOre, obsClay)
        GeodeRobotCost = (geodeOre, geodeObsidian)
    }

let private parseBlueprints (input: string) : Blueprint list =
    input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
    |> Seq.map parseBlueprintLine
    |> Seq.toList

// I miss read the assignment you must try all possible scenarios in order to figure what's best
// I smell memoization for part 2
let private qualityLevel (minutes: int) (blueprint: Blueprint) =
    let mutable oreCollected = 0<ore>
    let mutable clayCollected = 0<clay>
    let mutable obsidianCollected = 0<obsidian>
    let mutable geodeCollected = 0<geode>
    let mutable oreRobots = 1
    let mutable clayRobots = 0
    let mutable obsidianRobots = 0
    let mutable geodeRobots = 0

    for _ in 0..minutes do
        let oreGeodeRobotReq, obsidianGeodeRobotReq = blueprint.GeodeRobotCost

        printfn "%A" (oreCollected, clayCollected, obsidianCollected, geodeCollected)
        printfn "%A" (oreRobots, clayRobots, obsidianRobots, geodeRobots)
        printfn ""

        if blueprint.OreRobotCost <= oreCollected then
            oreRobots <- oreRobots + 1
            oreCollected <- oreCollected - blueprint.OreRobotCost

        if oreGeodeRobotReq <= oreCollected && obsidianGeodeRobotReq <= obsidianCollected then
            geodeRobots <- geodeRobots + 1
            oreCollected <- oreCollected - oreGeodeRobotReq
            obsidianCollected <- obsidianCollected - obsidianGeodeRobotReq
        
        let oreObisidianRobotReq, clayObsidianRobotReq = blueprint.ObsidianRobotCost 

        if oreObisidianRobotReq <= oreCollected && clayObsidianRobotReq <= clayCollected then
            obsidianRobots <- obsidianRobots + 1
            oreCollected <- oreCollected - oreObisidianRobotReq
            clayCollected <- clayCollected - clayObsidianRobotReq

        if blueprint.ClayRobotCost <= oreCollected then
            clayRobots <- clayRobots + 1
            oreCollected <- oreCollected - blueprint.ClayRobotCost

        oreCollected <- oreCollected + oreRobots * 1<ore>
        clayCollected <- clayCollected + clayRobots * 1<clay>
        obsidianCollected <- obsidianCollected + obsidianRobots * 1<obsidian>
        geodeCollected <- geodeCollected + geodeRobots * 1<geode>
            
    geodeCollected

let private maximumQualityLevel minutes blueprint =
        let geodeRobotOreCost, max_obsReq = blueprint.GeodeRobotCost 
        let obsidianRobotOreCost, max_clayReq = blueprint.ObsidianRobotCost 

        let max_oreReq = 
            blueprint.OreRobotCost 
            |> max blueprint.ClayRobotCost
            |> max geodeRobotOreCost
            |> max obsidianRobotOreCost
        
        let rec nextMinute (ore, clay, obs, geo, oreRobots, clayRobots, obsRobots, geoRobots) =
            let oreCollected = ore + oreRobots * 1<ore>
            let clayCollected = clay + clayRobots * 1<clay>
            let obsCollected = obs + obsRobots * 1<obsidian>
            let geoCollected = geo + geoRobots * 1<geode>
            
            let tryBuildOreRobot = 
                if oreRobots >= int max_oreReq then
                    None
                else
                    match blueprint with
                    | { OreRobotCost = cost } when ore >= cost -> 
                        Some (oreCollected - cost, clayCollected, obsCollected, geoCollected, oreRobots + 1, clayRobots, obsRobots, geoRobots)
                    | _ -> None

            let tryBuildClayRobot =
                if  clayRobots >= int max_clayReq then
                    None
                else
                    match blueprint with
                    | { ClayRobotCost = cost } when ore >= cost -> Some (oreCollected - cost, clayCollected, obsCollected, geoCollected, oreRobots, clayRobots + 1, obsRobots, geoRobots)
                    | _ -> None

            let tryBuildObsidianRobot = 
                if  obsRobots >= int max_obsReq then
                    None
                else
                    match blueprint with
                    | { ObsidianRobotCost = oreCost, clayCost } when ore >= oreCost && clay >= clayCost -> Some (oreCollected - oreCost, clayCollected - clayCost, obsCollected, geoCollected, oreRobots, clayRobots, obsRobots + 1, geoRobots)
                    | _ -> None

            let tryBuildGeodeRobot = 
                match blueprint with
                | { GeodeRobotCost = oreCost, obsCost } when ore >= oreCost && obs >= obsCost -> Some (oreCollected - oreCost, clayCollected, obsCollected - obsCost, geoCollected, oreRobots, clayRobots, obsRobots, geoRobots + 1)
                | _ -> None


            [
                tryBuildOreRobot
                tryBuildClayRobot
                tryBuildObsidianRobot
                tryBuildGeodeRobot
            ]
            |> List.collect Option.toList
            |> List.append [oreCollected, clayCollected, obsCollected, geoCollected, oreRobots, clayRobots, obsRobots, geoRobots]
        
        seq { 1..minutes }
        |> Seq.fold 
            (fun state minute -> 
                let next =
                    state 
                    |> List.collect nextMinute
                    |> List.distinct
                    
                printfn "%i - %i" minute (next |> List.length)

                let max_geodeRobots = next |> List.map (fun (_,_,_,_,_,_,_,x) -> x) |> List.max

                if max_geodeRobots > 0 then
                    next |> List.filter (fun  (_,_,_,_,_,_,_,x) -> x > max_geodeRobots - 2)
                else
                    next)
            [0<ore>, 0<clay>, 0<obsidian>, 0<geode>, 1, 0, 0, 0]
        |> Seq.map (fun (_,_,_,x,_,_,_,_) -> x) 
        |> Seq.max    

let sumOfQualityLeves input = // 33 978
    input
    |> parseBlueprints
    |> Seq.map (maximumQualityLevel 24)
    |> Seq.mapi (fun i x -> 
        printfn "!! %i - %i !!" (i + 1) x
        (i + 1) * x)
    |> Seq.sum

let productOfGeodeOpened input = // 3472 15939
    input
    |> parseBlueprints
    |> Seq.takeWhile (fun { Id = id } -> id <= 3)
    |> Seq.map (maximumQualityLevel 32 >> int)
    |> Seq.mapi (fun i x -> printfn "!! %i - %i !!" (i + 1) x; x)
    |> Seq.reduce (*)