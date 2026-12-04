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
            int sum = 0;
            foreach (string barcode in barcodes) {
                sum += MinBarcodeInstructionLength(barcode);
            }
            return sum;
        }
        public override int Part2() {
            // join all the barcodes to simplify the reading
            string barcode = String.Join("", barcodes);
            return MinBarcodeInstructionLength(barcode);
        }
        private int MinBarcodeInstructionLength(string barcode) {
            // use an incrementing loop on ValidInstructionLength to determine the minimum length
            // cannot use binary search since higher values may be false while lower values aren't
            // but it requires that all values len and above for a given barcode return True
            for (int len = 1; len <= barcode.Length; len++) {
                if (ValidInstructionLength(barcode, len)) return len;
            }
            return -1;
        }
        // validate if an instruction with a given length is valid for the provided barcode
        private bool ValidInstructionLength(string barcode, int len) {
            // simulate discovering and verifying the instruction of the given length
            char[] inst = new char[len];
            for (int i = 0; i < barcode.Length; i++) {
                if (barcode[i] == UNKNOWN_COLOUR) continue; // treat '?' as a free use character since it can swap with anything

                // no character assigned to the position in the instruction yet
                if (inst[i % inst.Length] == '\0') {
                    inst[i % inst.Length] = barcode[i];
                    continue;
                }

                // instruction was invalid i.e. mismatched
                if (inst[i % inst.Length] != barcode[i]) return false;
            }
            return true;
        }
    }
}