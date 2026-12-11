input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day03\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day03\input.txt"

# part 1
forest = open(input_path, "r").readlines()
row_len = len(forest)
col_len = len(forest[0].rstrip())
squares = 0

for x in range(row_len):
    for y in range(col_len):
        if forest[x][y] == "#":
            i = 1
            while i + x < row_len and i + y < col_len:
                if (
                    forest[x + i][y] == "#"
                    and forest[x + i][y + i] == "#"
                    and forest[x][y + i] == "#"
                ):
                    squares += 1
                i += 1

print(squares)

# part 2
squares_any_rotation = 0

for x in range(row_len):
    for y in range(col_len):
        if forest[x][y] == "#":
            max_span = row_len - x if row_len - x > col_len - y else col_len - y

            for i in range(1, max_span):
                if x + i >= row_len or y + i >= col_len:
                    break

                for j in range(max_span):
                    top_rx_x = x + j
                    top_rx_y = y + i
                    low_rx_x = x + j + i
                    low_rx_y = y + i - j
                    low_lx_x = x + i
                    low_lx_y = y - j

                    if top_rx_x >= row_len or low_lx_y < 0 or low_rx_x >= row_len:
                        break

                    if (
                        forest[top_rx_x][top_rx_y] == "#"
                        and forest[low_rx_x][low_rx_y] == "#"
                        and forest[low_lx_x][low_lx_y] == "#"
                    ):
                        squares_any_rotation += 1

print(squares_any_rotation)
