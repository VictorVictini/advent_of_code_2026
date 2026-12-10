namespace AdventOfCode2026 {
    public class Day5 : Day<int> {
        private Button[] microwave;
        public Day5() {
            microwave = ReadFile();
        }
        private Button[] ReadFile() {
            string[] chunks = File.ReadAllText("inputs/day5.txt").ToLower().Trim().Split(" ");
            Button[] buttons = new Button[chunks.Length];

            // parse each button
            for (int i = 0; i < chunks.Length; i++) {
                string chunk = chunks[i];

                // checking if it's an octal button
                if (chunk == "[oct]") {
                    buttons[i] = new Button(
                        Instruction.TRANSFORM_OCTAL,
                        new int[0]
                    );

                // check if it's requiring the rightmost digit to be removed
                } else if (chunk == "[bksp]") {
                    buttons[i] = new Button(
                        Instruction.REMOVE_RIGHTMOST,
                        new int[0]
                    );

                // check if it's a multiplication context
                } else if (chunk[1] == '*') {
                    buttons[i] = new Button(
                        Instruction.MULTIPLY,
                        new int[1]{chunk[2] - '0'}
                    );

                // check if it's a division context
                } else if (chunk[1] == '/') {
                    buttons[i] = new Button(
                        Instruction.DIVIDE,
                        new int[1]{chunk[2] - '0'}
                    );

                // check if it's a replacement context
                } else if (chunk.Length == 6 && chunk[2] == '-' && chunk[3] == '>') {
                    buttons[i] = new Button(
                        Instruction.REPLACE,
                        new int[2]{
                            chunk[1] - '0',
                            chunk[4] - '0'
                        }
                    );
                    
                // append a number
                } else {
                    buttons[i] = new Button(
                        Instruction.APPEND,
                        new int[1]{chunk[1] - '0'}
                    );
                }
            }
            return buttons;
        }
        public override int Part1() {
            int MAX_INSTRUCTIONS_COUNT = 3;

            // find all values reached via 3 or less instructions
            HashSet<int> found = new HashSet<int>{0};

            // we store changes from every iteration
            HashSet<int> changes = new HashSet<int>{0};

            // exhausting all options with at most 3 instructions
            for (int i = 0; i < MAX_INSTRUCTIONS_COUNT; i++) {
                HashSet<int> nextChanges = new HashSet<int>();

                foreach (int num in changes) {
                    // apply every button to the number
                    foreach (Button button in microwave) {
                        int nextNum = button.ApplyInstruction(num);
                        if (found.Contains(nextNum)) continue;
                        nextChanges.Add(nextNum);
                        found.Add(nextNum);
                    }
                }

                changes = nextChanges;
            }

            // sum all values found
            int total = 0;
            foreach (int value in found) {
                total += value;
            }
            return total;
        }
        public override int Part2() {
            int MAX_VALUE = 9999;

            // find all values reached with 4 or less digits
            bool[] found = new bool[MAX_VALUE + 1];
            found[0] = true;

            // we store changes from every iteration
            HashSet<int> changes = new HashSet<int>{0};

            // exhausting all options with at most 3 instructions
            while (changes.Count > 0) {
                HashSet<int> nextChanges = new HashSet<int>();

                foreach (int num in changes) {
                    // apply every button to the number
                    foreach (Button button in microwave) {
                        int nextNum = button.ApplyInstruction(num);
                        if (nextNum > MAX_VALUE) continue;
                        if (found[nextNum]) continue;
                        nextChanges.Add(nextNum);
                        found[nextNum] = true;
                    }
                }

                changes = nextChanges;
            }

            // sum all values found
            int total = 0;
            for (int i = 1; i < found.Length; i++) {
                if (found[i]) total += i;
            }
            return total;
        }
    }
    public enum Instruction {
        APPEND,
        MULTIPLY,
        DIVIDE,
        REPLACE,
        TRANSFORM_OCTAL,
        REMOVE_RIGHTMOST
    };
    public class Button {
        public Instruction inst;
        public int[] values;
        public Button(Instruction inst, int[] values) {
            this.inst = inst;
            this.values = values;
        }
        // applies the given instruction (and pre-selected values) to a given number
        public int ApplyInstruction(int num) => inst switch {
            Instruction.APPEND => num * 10 + values[0],
            Instruction.MULTIPLY => num * values[0],
            Instruction.DIVIDE => num / values[0],
            Instruction.REPLACE => ReplaceAWithB(num, values[0], values[1]),
            Instruction.TRANSFORM_OCTAL => TransformOctal(num),
            Instruction.REMOVE_RIGHTMOST => num / 10,
            _ => -1
        };
        // replaces all occurrences of the digit A in num with the digit B
        private int ReplaceAWithB(int num, int A, int B) {
            // handling edge case of 0 value
            if (num == A) return B;

            // assumes num isn't negative
            int res = 0;
            int count = 0;
            while (num > 0) {
                int remainder = num % 10;
                if (remainder == A) {
                    res = res * 10 + B;
                } else {
                    res = res * 10 + remainder;
                }
                num /= 10;
                count++;
            }

            // reverse back to ordinary order
            res = ReverseNum(res);

            // handles missing 0s at the end
            int temp = res;
            while (count > 0) {
                if (temp == 0) {
                    res *= 10;
                    if (A == 0) res += B;
                }
                temp /= 10;
                count--;
            }
            return res;

            // // alternative choice
            // return Convert.ToInt32(num.ToString().Replace((char)(A + '0'), (char)(B + '0')));
        }
        // transforms the number into its octal form
        private int TransformOctal(int num) {
            // assumes num isn't negative
            int res = 0;
            int count = 0;
            while (num > 0) {
                res = res * 10 + (num % 8);
                num /= 8;
                count++;
            }

            // reverse back to ordinary order
            res = ReverseNum(res);

            // handles missing 0s at the end
            int temp = res;
            while (count > 0) {
                if (temp == 0) {
                    res *= 10;
                }
                temp /= 10;
                count--;
            }
            return res;

            // // alternative choice
            // return Convert.ToInt32(Convert.ToString(num, 8));
        }
        // reverses the order of digits in a given number
        private int ReverseNum(int num) {
            // assumes num isn't negative
            int res = 0;
            while (num > 0) {
                res = res * 10 + (num % 10);
                num /= 10;
            }
            return res;
        }
    }
}