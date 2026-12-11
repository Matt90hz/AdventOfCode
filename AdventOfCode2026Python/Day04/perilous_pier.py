input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day04\input.test.txt"
input_path = r"D:\VisualStudio\AdventOfCode\AdventOfCode2026Python\Day04\input.txt"

# part 1
all_barcode = open(input_path, "r").readlines()
instructions = 0

for barcode in all_barcode:
    barcode = list(barcode.rstrip())
    barcode_len = len(barcode)

    for ch_size in range(1, barcode_len + 1):
        chunks = [barcode[i : i + ch_size] for i in range(0, barcode_len, ch_size)]
        match = True

        for i in range(len(chunks) - 1):
            a = chunks[i]
            b = chunks[i + 1]

            for j in range(len(b)):
                x = a[j]
                y = b[j]

                if x == y or x == "?":
                    continue
                elif y == "?":
                    b[j] = x
                else:
                    match = False
                    break

            if not match:
                break

        if match:
            instructions += ch_size
            break

print(instructions)

# part 2
instructions = 0
barcode = list("".join(s.rstrip() for s in all_barcode))
barcode_len = len(barcode)

for chunk_size in range(1, barcode_len + 1):
    chunks = [barcode[i : i + chunk_size] for i in range(0, barcode_len, chunk_size)]
    match = True

    for i in range(len(chunks) - 1):
        a = chunks[i]
        b = chunks[i + 1]

        for j in range(len(b)):
            x = a[j]
            y = b[j]

            if x == y or x == "?":
                continue
            elif y == "?":
                b[j] = x
            else:
                match = False
                break

        if not match:
            break

    if match:
        instructions += chunk_size
        break

print(instructions)
