namespace AdventOfCode2026 {
    public class Day1 : Day<int> {
        private List<int> IDs;
        private Dictionary<int, int> counts;
        public Day1() {
            (IDs, counts) = ReadFile();
        }
        private (List<int>, Dictionary<int, int>) ReadFile() {
            string[] lines = File.ReadAllLines("inputs/day1.txt");            
            Dictionary<int, int> tempCounts = new Dictionary<int, int>();
            for (int i = 0; i < lines.Length; i++) {
                int id = Convert.ToInt32(lines[i]);
                if (!tempCounts.ContainsKey(id)) tempCounts[id] = 0;
                tempCounts[id]++;
            }
            return (new List<int>(tempCounts.Keys), tempCounts);
        }
        public override int Part1() {
            // find 3 most common (i.e. largest counts) from the result
            IDs.Sort((first, second) => {
                return counts[second].CompareTo(counts[first]);
            });
            return IDs[0] * IDs[1] * IDs[2];
        }
        public override int Part2() {
            // find 3 least common (i.e. smallest counts) from the result
            IDs.Sort((first, second) => {
                return counts[first].CompareTo(counts[second]);
            });
            return IDs[0] * IDs[1] * IDs[2];
        }
    }
}