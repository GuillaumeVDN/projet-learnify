using System.Data.SqlClient;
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

        public Simulation(SqlDataReader reader) {
            IdSimulation = reader.GetInt32(0);
            SimulationName = reader.GetString(1);
            IdChapter = reader.GetInt32(2);
            Type = reader.GetInt32(3);
            
            UIOpenPageCommand = new UIDelegateCommand(_ => {
                VRSettingsManager.INST.ActiveSimulation = (VRSimulationEnum) IdSimulation;
                VRSimulationManager.INST.ResetActiveSimulation();
                PageRoot.INST.ShownSimulation = this;
                PageRoot.INST.CommandSimulationPage.Execute(null);
            });
        }
        
        public override string ToString() => $"IdSimulation: {IdSimulation}, SimulationName: {SimulationName}, IdChapter: {IdChapter}, Type: {Type}";
    }
}
