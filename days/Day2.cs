namespace AdventOfCode2026 {
    public class Day2 : Day<int> {
        const char INITIAL_POSITION = 'r';
        Dictionary<char, int> positions = new Dictionary<char, int>{
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };
        private string program;
        public Day2() {
            program = ReadFile();
        }
        private string ReadFile() {
            return File.ReadAllText("inputs/day2.txt").Trim();
        }
        public override int Part1() {
            char curr = INITIAL_POSITION;
            int total = 0;
            for (int i = 0; i < program.Length; i++) {
                if (positions[curr] >= positions[program[i]]) {
                    // account for 'looping' the waypoints
                    total += positions.Count - positions[curr] + positions[program[i]];
                } else {
                    // simple subtraction to find the difference in positions
                    total += positions[program[i]] - positions[curr];
                }
                curr = program[i];
            }
            return total;
        }
        public override int Part2() {
            return -1;
        }
    }
}