input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day02\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day02\input.txt"

# part 1
waypoints_pattern = "roygbv"
program = open(input_path, 'r').readline()
distance = 0

for next_waypoint in program:
    while True:
        distance += 1
        pos = distance % 6
        if waypoints_pattern[pos] == next_waypoint:
            break
    
print(distance)

# part 2
distance = 0
program = list(program)

while program:
    instruction_index = distance % 6
    instruction = waypoints_pattern[instruction_index]

    for i in reversed(range(7)):
        instruction = waypoints_pattern[(instruction_index + i) % 6]
        if instruction in program:
            distance += i
            program.remove(instruction)
            break

    
print (distance)