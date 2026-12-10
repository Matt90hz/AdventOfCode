# input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day01\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day01\input.txt"

ids_count = {}

with open(input_path) as ids:
    for id in map(int, ids):
        if id in ids_count:
            ids_count[id] = ids_count[id] + 1
        else:
            ids_count[id] = 1

ids_count = sorted(ids_count.items(), key=lambda x: x[1])

part_1 = ids_count[-1][0] * ids_count[-2][0] * ids_count[-3][0]

print(part_1)

part_2 = ids_count[0][0] * ids_count[1][0] * ids_count[2][0]

print(part_2)
