from queue import PriorityQueue
from itertools import combinations

input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day06\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day06\input.txt"

# part 1

manual = open(input_path, "r").readlines()
grid = {}

for line in manual:
    [id, connections] = line.strip().split("-")
    grid[id] = set(connections.split(","))

for id in list(grid.keys()):
    for c in grid[id]:
        if c not in grid:
            grid[c] = set()

for id in list(grid.keys()):
    for c in grid[id]:
        grid[c].add(id)

last_standing = dict(grid)

for id in last_standing:
    last_standing[id] = set(last_standing[id])

while len(last_standing) > 1:
    borders = {id for id, conn in last_standing.items() if len(conn) < 4}

    for b in borders:
        last_standing.pop(b, None)
        for id in last_standing:
            last_standing[id].discard(b)

print(next(iter(last_standing.keys())))

# part 2

coordinates = {}
corners = {id for id, conn in grid.items() if len(conn) == 2}
borders = {id for id, conn in grid.items() if len(conn) < 4}
seen = set()

corner = corners.pop()
curr = corner
seen.add(curr)
coordinates[curr] = (0, 0)

while not all(x in coordinates for x in ["1", "2", "3", "2026"]):
    corner_x, _ = coordinates[corner]

    while curr not in corners:
        _, curr_y = coordinates[curr]
        conn = grid[curr]
        conn = conn.difference(seen)
        curr = next(c for c in conn if len(grid[c].difference(seen)) < 3)
        seen.add(curr)
        coordinates[curr] = (corner_x, curr_y + 1)
        # print(curr, conn, corner_x, curr_y + 1)

    corners.clear()
    corners.add(grid[curr].difference(seen).pop())

    curr = grid[corner].difference(seen).pop()
    corner = curr
    seen.add(curr)

    conn = grid[curr].difference(seen)
    curr = next(c for c in conn if len(grid[c].intersection(coordinates.keys())) > 0)
    coordinates[corner] = (corner_x + 1, 0)
    coordinates[curr] = (corner_x + 1, 1)
    seen.add(curr)


print(coordinates["1"])
print(coordinates["2"])
print(coordinates["3"])
print(coordinates["2026"])
# 28, 53 lucky find where there is only translation
# I will not change the code to try every possible rotation and flip
# Annoying problem :(
