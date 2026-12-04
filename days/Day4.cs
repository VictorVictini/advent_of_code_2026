namespace AdventOfCode2026 {
    public class Day4 : Day<int> {
        private string[] barcodes;
        private char UNKNOWN_COLOUR = '?';
        public Day4() {
            barcodes = ReadFile();
        }
        private string[] ReadFile() {
            return File.ReadAllLines("inputs/day4.txt");
        }
        public override int Part1() {
            // try forcing it using instructions of length 1, then 2, and so on -- until a valid permutation occurs
            int sum = 0;
            foreach (string barcode in barcodes) {
                for (int len = 1; len <= barcode.Length; len++) {
                    // simulate discovering and verifying the instruction of the given length
                    char[] inst = new char[len];
                    bool found = true;
                    for (int i = 0; i < barcode.Length; i++) {
                        if (barcode[i] == UNKNOWN_COLOUR) continue; // treat '?' as a free use character since it can swap with anything

                        // no character assigned to the position in the instruction yet
                        if (inst[i % inst.Length] == '\0') {
                            inst[i % inst.Length] = barcode[i];
                            continue;
                        }

                        // instruction was invalid i.e. mismatched
                        if (inst[i % inst.Length] != barcode[i]) {
                            found = false;
                            break;
                        }
                    }

                    // no need to check further instruction lengths, since it was found
                    if (found) {
                        sum += len;
                        break;
                    }
                }
            }
            return sum;
        }
        public override int Part2() {
            return -1;
        }
    }
}