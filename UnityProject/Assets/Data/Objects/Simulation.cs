namespace Data.Objects {
    public class Simulation {
        public readonly int IdSimulation;
        public readonly string SimulationName;
        public readonly int IdChapter;
        public readonly int Type;

        public Simulation(int idSimulation, string simulationName, int idChapter, int type) {
            IdSimulation = idSimulation;
            SimulationName = simulationName;
            IdChapter = idChapter;
            Type = type;
        }
    }
}
