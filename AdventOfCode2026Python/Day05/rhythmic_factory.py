import time
from itertools import product
from functools import cache

input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day05\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day05\input.txt"

# part 1

buttons = open(input_path).read().split()
buttons = list(map(lambda x: x.strip("[]"), buttons))


def press(button: str, value: int = 0):
    match (button):
        case "oct":
            return int(oct(value)[2:])
        case "bksp":
            return int(value / 10)
        case b if b.startswith(("*", "/")):
            return int(eval(f"{value}{b}"))
        case b if b.isdigit():
            return eval(f"{value} * 10 + {b}")
        case b if "->" in b:
            return int(str(value).replace(b[0], b[-1]))


times = []

for b1 in buttons:
    v1 = press(b1)
    times.append(v1)

for b1, b2 in product(buttons, repeat=2):
    v1 = press(b1)
    v2 = press(b2, v1)
    times.append(v2)

for b1, b2, b3 in product(buttons, repeat=3):
    v1 = press(b1)
    v2 = press(b2, v1)
    v3 = press(b3, v2)
    times.append(v3)

print(sum(set(times)))

# part 2

times = set()


@cache
def press_sequence(buttons: tuple[str, ...]):
    match buttons:
        case ():
            return 0
        case (x,):
            return press(x)
        case (*rest, x):
            return press(x, press_sequence(tuple(rest)))


start = time.perf_counter()
combinations = list(map(lambda x: (x,), buttons))

while combinations:
    combination = combinations.pop()
    value = press_sequence(combination)

    if len(str(value)) > 4 or value in times:
        continue

    times.add(value)
    for b in buttons:
        combinations.append(combination + (b,))

elapsed = time.perf_counter() - start
print(f"Elapsed time: {elapsed:.6f} seconds")
print(sum(times))
