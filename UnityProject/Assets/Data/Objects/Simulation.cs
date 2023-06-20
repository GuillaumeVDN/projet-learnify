using System.Windows.Input;
using UI;
using Utils;
using VRSimulation;

namespace Data.Objects {
    public class Simulation {
        public int IdSimulation { get; }
        public string SimulationName { get; }
        public int IdChapter { get; }
        public int Type { get; }

        public ICommand UIOpenPageCommand { get; }

        public Simulation(int idSimulation, string simulationName, int idChapter, int type) {
            IdSimulation = idSimulation;
            SimulationName = simulationName;
            IdChapter = idChapter;
            Type = type;
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                VRSettingsManager.INST.ActiveSimulation = (VRSimulationEnum) IdSimulation;
                VRSimulationManager.INST.ResetSimulation();
                PageRoot.INST.ShownSimulation = this;
                PageRoot.INST.CommandSimulationPage.Execute(null);
            });
        }
    }
}
